using EventManagement.Application.Abstractions;
using EventManagement.Application.Services;
using EventManagement.Infrastructure.Persistence;
using EventManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace EventManagement.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(config.GetConnectionString("DefaultConnection"), sql => sql.EnableRetryOnFailure()));
        services.AddScoped<IEventRepository, EventRepository>(); services.AddScoped<IBookingRepository, BookingRepository>(); services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEventService, EventService>(); services.AddScoped<IBookingService, BookingService>(); services.AddScoped<IUserRepository, UserRepository>(); services.AddScoped<IUserService, UserService>(); services.AddScoped<IReportRepository, ReportRepository>(); services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IEmailService, LoggingEmailService>(); services.AddScoped<INotificationService, LoggingNotificationService>(); return services;
    }
}
