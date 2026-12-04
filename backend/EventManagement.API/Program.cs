using System.Text;
using Asp.Versioning;
using EventManagement.Application;
using EventManagement.Infrastructure;
using EventManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var configuredJwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(configuredJwtKey) || configuredJwtKey.Length < 32 || configuredJwtKey.StartsWith("replace-this", StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Configure Jwt:Key with a secret of at least 32 characters.");
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());
builder.Services.AddApplicationInsightsTelemetry();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o => { o.Password.RequiredLength = 10; o.Password.RequireDigit = true; o.User.RequireUniqueEmail = true; })
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(o => { o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; })
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true, ValidIssuer = jwt["Issuer"], ValidAudience = jwt["Audience"], IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)), ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = "role" });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("Participant", p => p.RequireRole("Participant"));
    o.AddPolicy("AnyAuthenticated", p => p.RequireAuthenticatedUser().RequireRole("Participant", "EventOrganiser", "SuperAdmin"));
    o.AddPolicy("Organiser", p => p.RequireRole("EventOrganiser"));
    o.AddPolicy("OrganiserOrAdmin", p => p.RequireRole("EventOrganiser", "SuperAdmin"));
    o.AddPolicy("SuperAdmin", p => p.RequireRole("SuperAdmin"));
});
builder.Services.AddRateLimiter(o => o.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions { PermitLimit = builder.Configuration.GetValue("RateLimiting:AuthPermitLimit", 10), Window = TimeSpan.FromMinutes(builder.Configuration.GetValue("RateLimiting:AuthWindowMinutes", 1)), QueueLimit = 0 })));
builder.Services.AddApiVersioning(o => { o.DefaultApiVersion = new ApiVersion(1, 0); o.AssumeDefaultVersionWhenUnspecified = false; o.ReportApiVersions = true; o.ApiVersionReader = new UrlSegmentApiVersionReader(); }).AddMvc();
builder.Services.AddApplication(); builder.Services.AddControllers(options => options.Filters.Add<EventManagement.API.Validation.FluentValidationFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => { o.SwaggerDoc("v1", new OpenApiInfo { Title = "Aditya Events API", Version = "v1" }); o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header }); o.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } }); });
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();
builder.Services.AddCors(o => o.AddPolicy("web", p => p.WithOrigins(builder.Configuration.GetSection("Web:Origins").Get<string[]>() ?? ["http://localhost:5173"]).AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseSerilogRequestLogging();
app.UseExceptionHandler(handler => handler.Run(async context =>
{
    var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var status = ex switch { UnauthorizedAccessException => 403, KeyNotFoundException => 404, EventManagement.Domain.Exceptions.DomainException or ArgumentException => 400, _ => 500 };
    var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails { Status = status, Title = status == 500 ? "An unexpected error occurred." : ex?.Message, Type = $"https://httpstatuses.com/{status}", Instance = context.Request.Path };
    context.Response.StatusCode = status; await context.Response.WriteAsJsonAsync(problem);
}));
app.UseRateLimiter(); app.UseCors("web");
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.MapHealthChecks("/health");
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup") || app.Environment.IsDevelopment()) await SeedData.InitializeAsync(app.Services);
app.Run();
public partial class Program { }
