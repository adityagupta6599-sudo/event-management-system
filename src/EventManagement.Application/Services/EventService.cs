using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Domain.Exceptions;
namespace EventManagement.Application.Services;
public sealed class EventService(IEventRepository events, IUnitOfWork unitOfWork) : IEventService
{
    public Task<PagedResult<EventDto>> SearchAsync(int page, int pageSize, string? search, EventCategory? category, DateTime? from, DateTime? to, EventStatus? status, bool publishedOnly, string? organiserId, CancellationToken ct = default) => events.SearchAsync(Math.Max(page, 1), Math.Clamp(pageSize, 1, 100), search, category, from, to, status, publishedOnly, organiserId, ct);
    public async Task<EventDto> CreateAsync(CreateEventRequest request, string organiserId, CancellationToken ct = default) { var e = new Event(request.Title, request.Description, request.Category, request.Venue, request.StartDateTime, request.EndDateTime, request.Capacity, organiserId); await events.AddAsync(e, ct); await unitOfWork.SaveChangesAsync(ct); return Map(e, 0, 0); }
    public async Task<EventDto> UpdateAsync(int id, UpdateEventRequest request, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(id, true, ct) ?? throw new KeyNotFoundException("Event not found."); EnsureOwner(e, actorId, isAdmin);
        var count = await events.CountConfirmedAsync(id, ct); e.UpdateDetails(request.Title, request.Description, request.Category, request.Venue, request.StartDateTime, request.EndDateTime, request.Capacity, count);
        await unitOfWork.SaveChangesAsync(ct); return Map(e, count, 0);
    }
    public async Task<EventDto> ChangeStatusAsync(int id, EventStatus status, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(id, true, ct) ?? throw new KeyNotFoundException("Event not found."); EnsureOwner(e, actorId, isAdmin);
        switch (status) { case EventStatus.Published: e.Publish(); break; case EventStatus.Cancelled: e.Cancel(); break; case EventStatus.Completed: e.Complete(); break; default: throw new DomainException("Invalid event status transition."); }
        await unitOfWork.SaveChangesAsync(ct); return Map(e, await events.CountConfirmedAsync(id, ct), 0);
    }
    public async Task<EventDto> GetAsync(int id, string? actorId, bool isAdmin, bool participant, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(id, false, ct) ?? throw new KeyNotFoundException("Event not found.");
        if (participant && e.Status != EventStatus.Published) throw new KeyNotFoundException("Event not found.");
        if (!participant && !isAdmin && actorId != e.OrganiserId) throw new UnauthorizedAccessException("You can only view your own events.");
        return Map(e, await events.CountConfirmedAsync(id, ct), await events.CountWaitlistedAsync(id, ct));
    }
    public async Task DeleteAsync(int id, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(id, true, ct) ?? throw new KeyNotFoundException("Event not found."); EnsureOwner(e, actorId, isAdmin); e.SoftDelete(); await unitOfWork.SaveChangesAsync(ct);
    }
    public async Task<IReadOnlyList<ParticipantDto>> ParticipantsAsync(int id, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(id, false, ct) ?? throw new KeyNotFoundException("Event not found."); EnsureOwner(e, actorId, isAdmin); return await events.GetParticipantsAsync(id, ct);
    }
    public Task<int?> WaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default) => events.GetWaitlistPositionAsync(eventId, userId, ct);
    private static void EnsureOwner(Event e, string actorId, bool isAdmin) { if (!isAdmin && e.OrganiserId != actorId) throw new UnauthorizedAccessException("You can only manage your own events."); }
    private static EventDto Map(Event e, int confirmed, int waitlisted) => new(e.Id, e.Title, e.Description, e.Category, e.Venue, e.StartDateTime, e.EndDateTime, e.Capacity, confirmed, waitlisted, e.Status, e.OrganiserId);
}
