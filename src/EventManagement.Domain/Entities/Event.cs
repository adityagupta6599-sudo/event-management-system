using EventManagement.Domain.Enums;
using EventManagement.Domain.Exceptions;
namespace EventManagement.Domain.Entities;
public class Event
{
    private Event() { }
    public Event(string title, string description, EventCategory category, string venue, DateTime startDateTime, DateTime endDateTime, int capacity, string organiserId)
    { UpdateDetails(title, description, category, venue, startDateTime, endDateTime, capacity, 0); OrganiserId = organiserId; }
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public EventCategory Category { get; private set; }
    public string Venue { get; private set; } = string.Empty;
    public DateTime StartDateTime { get; private set; }
    public DateTime EndDateTime { get; private set; }
    public int Capacity { get; private set; }
    public EventStatus Status { get; private set; } = EventStatus.Draft;
    public string OrganiserId { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    public bool IsDeleted { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public ICollection<Booking> Bookings { get; private set; } = new List<Booking>();
    public void UpdateDetails(string title, string description, EventCategory category, string venue, DateTime start, DateTime end, int capacity, int confirmedBookings)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 200) throw new DomainException("Title is required and must be at most 200 characters.");
        if (string.IsNullOrWhiteSpace(venue) || venue.Length > 300) throw new DomainException("Venue is required and must be at most 300 characters.");
        if (end <= start) throw new DomainException("Event end must be after its start.");
        if (capacity <= 0) throw new DomainException("Capacity must be greater than zero.");
        if (capacity < confirmedBookings) throw new DomainException("Capacity cannot be lower than confirmed bookings.");
        if (Status is EventStatus.Completed or EventStatus.Cancelled) throw new DomainException("A completed or cancelled event cannot be edited.");
        Title = title.Trim(); Description = description.Trim(); Category = category; Venue = venue.Trim(); StartDateTime = start; EndDateTime = end; Capacity = capacity; UpdatedAt = DateTime.UtcNow;
    }
    public void Publish() { if (Status != EventStatus.Draft) throw new DomainException("Only draft events can be published."); Status = EventStatus.Published; UpdatedAt = DateTime.UtcNow; }
    public void Complete() { if (Status != EventStatus.Published) throw new DomainException("Only published events can be completed."); Status = EventStatus.Completed; UpdatedAt = DateTime.UtcNow; }
    public void Cancel() { if (Status is EventStatus.Completed or EventStatus.Cancelled) throw new DomainException("Event cannot be cancelled in its current state."); Status = EventStatus.Cancelled; UpdatedAt = DateTime.UtcNow; }
    public void RegisterBookingAttempt() { if (Status != EventStatus.Published || StartDateTime <= DateTime.UtcNow) throw new DomainException("This event is not available for booking."); UpdatedAt = DateTime.UtcNow; }
    public void RegisterBookingCancellation() { UpdatedAt = DateTime.UtcNow; }
    public void SoftDelete() { if (Status == EventStatus.Published) throw new DomainException("Cancel a published event before deleting it."); IsDeleted = true; UpdatedAt = DateTime.UtcNow; }
}
