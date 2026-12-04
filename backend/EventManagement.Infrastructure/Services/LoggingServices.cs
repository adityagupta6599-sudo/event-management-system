using EventManagement.Application.Abstractions;
using EventManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
namespace EventManagement.Infrastructure.Services;
public sealed class LoggingEmailService(ILogger<LoggingEmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body, CancellationToken ct = default) { logger.LogInformation("Email queued to {Recipient}: {Subject}. Body: {Body}", to, subject, body); return Task.CompletedTask; }
}
public sealed class LoggingNotificationService(ILogger<LoggingNotificationService> logger, EventManagement.Infrastructure.Persistence.ApplicationDbContext db) : INotificationService
{
    public Task BookingConfirmedAsync(string userId, Event entity, CancellationToken ct = default) => Record(userId, "BookingConfirmed", $"Your booking for {entity.Title} is confirmed.", ct);
    public Task WaitlistPromotedAsync(string userId, Event entity, CancellationToken ct = default) => Record(userId, "WaitlistPromoted", $"A seat opened for {entity.Title}; your booking is confirmed.", ct);
    public Task EventReminderAsync(string userId, Event entity, CancellationToken ct = default) => Record(userId, "EventReminder", $"Reminder: {entity.Title} begins {entity.StartDateTime:O}.", ct);
    private async Task Record(string userId, string type, string message, CancellationToken ct) { logger.LogInformation("{Type} for user {UserId}: {Message}", type, userId, message); db.Notifications.Add(new EventManagement.Domain.Entities.Notification(userId, type, message)); await db.SaveChangesAsync(ct); }
}
