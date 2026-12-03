using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using EventManagement.Domain.Exceptions;
namespace EventManagement.Application.Services;
public sealed class BookingService(IBookingRepository bookings, IEventRepository events, IUnitOfWork unitOfWork, INotificationService notifications) : IBookingService
{
    public async Task<BookingDto> BookAsync(int eventId, string userId, CancellationToken ct = default)
    {
        using var tx = await unitOfWork.BeginTransactionAsync(ct);
        var e = await events.GetByIdAsync(eventId, true, ct) ?? throw new KeyNotFoundException("Event not found.");
        e.RegisterBookingAttempt();
        if (await bookings.GetActiveAsync(eventId, userId, ct) is not null) throw new DomainException("You already have an active booking for this event.");
        var confirmed = await events.CountConfirmedAsync(eventId, ct); var active = await bookings.GetActiveByEventAsync(eventId, ct);
        var status = confirmed < e.Capacity ? BookingStatus.Confirmed : BookingStatus.Waitlisted;
        var position = status == BookingStatus.Waitlisted ? active.Count(x => x.Status == BookingStatus.Waitlisted) + 1 : 0;
        var booking = new Booking(eventId, userId, status, position); await bookings.AddAsync(booking, ct);
        try { await unitOfWork.SaveChangesAsync(ct); }
        catch (Exception ex) when (ex.GetType().Name.Contains("DbUpdateConcurrency") || ex.GetType().Name.Contains("DbUpdateException")) { throw new DomainException("Booking could not be completed due to a concurrent update. Please try again."); }
        if (status == BookingStatus.Confirmed) await notifications.BookingConfirmedAsync(userId, e, ct);
        await tx.CommitAsync(ct);
        return new BookingDto(booking.Id, eventId, e.Title, status, booking.CreatedAt, null);
    }
    public async Task CancelAsync(int bookingId, string userId, bool isAdmin, CancellationToken ct = default)
    {
        using var tx = await unitOfWork.BeginTransactionAsync(ct);
        var candidates = await bookings.GetByUserAsync(userId, ct);
        var booking = isAdmin ? await bookings.GetByIdAsync(bookingId, ct) : candidates.FirstOrDefault(x => x.Id == bookingId);
        if (booking is null) throw new KeyNotFoundException("Booking not found.");
        var wasConfirmed = booking.Status == BookingStatus.Confirmed; booking.Cancel();
        booking.Event.RegisterBookingCancellation();
        Booking? promoted = null;
        if (wasConfirmed)
        {
            promoted = (await bookings.GetActiveByEventAsync(booking.EventId, ct)).Where(x => x.Status == BookingStatus.Waitlisted && x.Id != booking.Id).OrderBy(x => x.WaitlistPosition).ThenBy(x => x.CreatedAt).FirstOrDefault();
            promoted?.Promote();
        }
        await unitOfWork.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        if (promoted is not null) await notifications.WaitlistPromotedAsync(promoted.UserId, booking.Event, ct);
    }
    public async Task<IReadOnlyList<BookingDto>> HistoryAsync(string userId, CancellationToken ct = default) =>
        (await bookings.GetByUserAsync(userId, ct)).Select(x => new BookingDto(x.Id, x.EventId, x.Event.Title, x.Status, x.CreatedAt, x.CancelledAt)).ToArray();
    public async Task<IReadOnlyList<ParticipantDto>> EventBookingsAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var e = await events.GetByIdAsync(eventId, false, ct) ?? throw new KeyNotFoundException("Event not found.");
        if (!isAdmin && e.OrganiserId != actorId) throw new UnauthorizedAccessException("You can only view bookings for your own events.");
        return await events.GetParticipantsAsync(eventId, ct);
    }
    public Task<int?> WaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default) => events.GetWaitlistPositionAsync(eventId, userId, ct);
}
