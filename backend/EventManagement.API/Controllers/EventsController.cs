using System.Security.Claims;
using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EventManagement.API.Controllers;
/// <summary>Provides role-scoped event discovery and event management.</summary>
[ApiController, Asp.Versioning.ApiVersion(1.0), Route("api/v{version:apiVersion}/events")]
public sealed class EventsController(IEventService events, IBookingService bookings) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [Authorize(Policy = "AnyAuthenticated"), HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> Search([FromQuery] int page = 1, [FromQuery] int pageSize = 12, [FromQuery] string? search = null, [FromQuery] EventCategory? category = null, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null, CancellationToken ct = default)
    { var participant = User.IsInRole("Participant"); var admin = User.IsInRole("SuperAdmin"); var owner = User.IsInRole("EventOrganiser") && !admin ? UserId : null; return Ok(await events.SearchAsync(page, pageSize, search, category, from, to, participant ? EventStatus.Published : null, participant, owner, ct)); }
    [Authorize(Policy = "AnyAuthenticated"), HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> Get(int id, CancellationToken ct) => Ok(await events.GetAsync(id, UserId, User.IsInRole("SuperAdmin"), User.IsInRole("Participant"), ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpGet("my-events")]
    public async Task<ActionResult<PagedResult<EventDto>>> Mine([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) => Ok(await events.SearchAsync(page, pageSize, null, null, null, null, null, false, User.IsInRole("SuperAdmin") ? null : UserId, ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpPost]
    public async Task<ActionResult<EventDto>> Create(CreateEventRequest request, CancellationToken ct) { var result = await events.CreateAsync(request, UserId, ct); return Created($"/api/v1/events/{result.Id}", result); }
    [Authorize(Policy = "OrganiserOrAdmin"), HttpPut("{id:int}")]
    public async Task<ActionResult<EventDto>> Update(int id, UpdateEventRequest request, CancellationToken ct) => Ok(await events.UpdateAsync(id, request, UserId, User.IsInRole("SuperAdmin"), ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { await events.DeleteAsync(id, UserId, User.IsInRole("SuperAdmin"), ct); return NoContent(); }
    [Authorize(Policy = "OrganiserOrAdmin"), HttpPost("{id:int}/publish")]
    public async Task<ActionResult<EventDto>> Publish(int id, CancellationToken ct) => Ok(await events.ChangeStatusAsync(id, EventStatus.Published, UserId, User.IsInRole("SuperAdmin"), ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<EventDto>> Cancel(int id, CancellationToken ct) => Ok(await events.ChangeStatusAsync(id, EventStatus.Cancelled, UserId, User.IsInRole("SuperAdmin"), ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpPost("{id:int}/complete")]
    public async Task<ActionResult<EventDto>> Complete(int id, CancellationToken ct) => Ok(await events.ChangeStatusAsync(id, EventStatus.Completed, UserId, User.IsInRole("SuperAdmin"), ct));
    [Authorize(Policy = "OrganiserOrAdmin"), HttpGet("{id:int}/bookings")]
    public async Task<ActionResult<IReadOnlyList<EventManagement.Application.DTOs.ParticipantDto>>> Participants(int id, CancellationToken ct) => Ok(await bookings.EventBookingsAsync(id, UserId, User.IsInRole("SuperAdmin"), ct));
}
