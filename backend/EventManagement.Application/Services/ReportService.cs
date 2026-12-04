using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
namespace EventManagement.Application.Services;
public sealed class ReportService(IReportRepository reports) : IReportService
{
    public Task<DashboardDto> DashboardAsync(string actorId, bool isAdmin, CancellationToken ct = default) => reports.DashboardAsync(actorId, isAdmin, ct);
    public async Task<string> ParticipantsCsvAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        if (!await reports.EventInScopeAsync(eventId, actorId, isAdmin, ct)) throw new KeyNotFoundException("Event not found.");
        var rows = await reports.ParticipantsAsync(eventId, ct); static string Q(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
        return "Name,Email,Status,RegisteredAt,WaitlistPosition\r\n" + string.Join("\r\n", rows.Select(x => string.Join(",", Q(x.DisplayName), Q(x.Email), Q(x.Status.ToString()), Q(x.CreatedAt.ToString("O")), Q(x.WaitlistPosition.ToString()))));
    }
}
