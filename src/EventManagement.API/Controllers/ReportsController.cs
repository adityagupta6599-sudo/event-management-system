using System.Security.Claims;
using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EventManagement.API.Controllers;
[ApiController, Asp.Versioning.ApiVersion(1.0), Authorize(Policy = "OrganiserOrAdmin"), Route("api/v{version:apiVersion}/reports")]
public sealed class ReportsController(IReportService reports) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard(CancellationToken ct) => Ok(await reports.DashboardAsync(UserId, User.IsInRole("SuperAdmin"), ct));
    [HttpGet("events/{eventId:int}/participants.csv")]
    public async Task<IActionResult> ParticipantsCsv(int eventId, CancellationToken ct) => File(System.Text.Encoding.UTF8.GetBytes(await reports.ParticipantsCsvAsync(eventId, UserId, User.IsInRole("SuperAdmin"), ct)), "text/csv", $"event-{eventId}-participants.csv");
}
