using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
namespace EventManagement.Infrastructure.Persistence;
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); await db.Database.MigrateAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "SuperAdmin", "EventOrganiser", "Participant" }) if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>(); var email = config["SeedAdmin:Email"]; var password = config["SeedAdmin:Password"];
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(); ApplicationUser? user = null;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData").LogWarning("SeedAdmin credentials are not configured; no SuperAdmin was created.");
        else
        {
            user = await users.FindByEmailAsync(email);
            if (user is null) { user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, DisplayName = "System Administrator" }; var created = await users.CreateAsync(user, password); if (!created.Succeeded) throw new InvalidOperationException(string.Join("; ", created.Errors.Select(x => x.Description))); }
            if (!await users.IsInRoleAsync(user, "SuperAdmin")) await users.AddToRoleAsync(user, "SuperAdmin");
        }
        if (appEnvironment(provider) == "Development" && user is not null && !await db.Events.AnyAsync())
        {
            var now = DateTime.UtcNow; db.Events.AddRange(
                new Event("Designing for Connection", "A day of talks and workshops for people building better experiences.", EventCategory.Conference, "The Foundry, Bengaluru", now.AddDays(21), now.AddDays(21).AddHours(7), 180, user.Id),
                new Event("Hands-on Product Thinking", "A small-group workshop for turning ideas into useful products.", EventCategory.Workshop, "Studio 12, Mumbai", now.AddDays(35), now.AddDays(35).AddHours(3), 32, user.Id),
                new Event("Culture in Motion", "An evening celebrating performance, food and local artists.", EventCategory.Cultural, "Riverside Hall, Pune", now.AddDays(49), now.AddDays(49).AddHours(4), 120, user.Id));
            await db.SaveChangesAsync(); foreach (var e in await db.Events.ToListAsync()) e.Publish(); await db.SaveChangesAsync();
        }
    }
    private static string appEnvironment(IServiceProvider provider) => provider.GetRequiredService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>().EnvironmentName;
}
