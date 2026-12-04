using System.Security.Claims;
using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EventManagement.API.Controllers;
/// <summary>Manages participant bookings and waitlist status.</summary>
[ApiController, Asp.Versioning.ApiVersion(1.0), Authorize(Policy = "Participant"), Route("api/v{version:apiVersion}/bookings")]
public sealed class BookingsController(IBookingService bookings) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpPost("{eventId:int}")]
    public async Task<ActionResult<BookingDto>> Book(int eventId, CancellationToken ct) => Ok(await bookings.BookAsync(eventId, UserId, ct));
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct) { await bookings.CancelAsync(id, UserId, false, ct); return NoContent(); }
    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> Mine(CancellationToken ct) => Ok(await bookings.HistoryAsync(UserId, ct));
    [HttpGet("events/{eventId:int}/waitlist-position")]
    public async Task<IActionResult> WaitlistPosition(int eventId, CancellationToken ct) { var position = await bookings.WaitlistPositionAsync(eventId, UserId, ct); return position is null ? NotFound() : Ok(new { eventId, position }); }
}
