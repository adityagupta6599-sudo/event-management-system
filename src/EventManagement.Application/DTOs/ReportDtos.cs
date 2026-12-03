namespace EventManagement.Application.DTOs;
public record DashboardDto(int TotalEvents, int PublishedEvents, int TotalBookings, int ActiveParticipants, IReadOnlyList<UpcomingEventDto> Upcoming, IReadOnlyList<EventBookingSummaryDto> BookingsPerEvent, IReadOnlyList<CategoryBookingDto> BookingsPerCategory, IReadOnlyList<UtilisationDto> Utilisation);
public record UpcomingEventDto(int Id, string Title, DateTime StartDateTime, string Venue);
public record EventBookingSummaryDto(int Id, string Title, int Capacity, int Confirmed, int Waitlisted);
public record CategoryBookingDto(string Category, int Bookings);
public record UtilisationDto(int EventId, string Title, double Percentage);
