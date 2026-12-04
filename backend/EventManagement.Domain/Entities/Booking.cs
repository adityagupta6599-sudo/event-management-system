using EventManagement.Domain.Enums;
using EventManagement.Domain.Exceptions;
namespace EventManagement.Domain.Entities;
public class Booking
{
    private Booking() { }
    public Booking(int eventId, string userId, BookingStatus status, int waitlistPosition = 0) { EventId = eventId; UserId = userId; Status = status; WaitlistPosition = waitlistPosition; CreatedAt = DateTime.UtcNow; }
    public int Id { get; private set; }
    public int EventId { get; private set; }
    public Event Event { get; private set; } = null!;
    public string UserId { get; private set; } = string.Empty;
    public BookingStatus Status { get; private set; }
    public int WaitlistPosition { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public void Cancel() { if (Status == BookingStatus.Cancelled) throw new DomainException("Booking is already cancelled."); Status = BookingStatus.Cancelled; CancelledAt = DateTime.UtcNow; WaitlistPosition = 0; }
    public void Promote() { if (Status != BookingStatus.Waitlisted) throw new DomainException("Only waitlisted bookings can be promoted."); Status = BookingStatus.Confirmed; WaitlistPosition = 0; }
}
