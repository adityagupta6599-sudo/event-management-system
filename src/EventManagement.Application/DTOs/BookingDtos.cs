using EventManagement.Domain.Enums;
namespace EventManagement.Application.DTOs;
public record BookingDto(int Id, int EventId, string EventTitle, BookingStatus Status, DateTime CreatedAt, DateTime? CancelledAt);
public record ParticipantDto(string UserId, string DisplayName, string Email, BookingStatus Status, DateTime CreatedAt, int WaitlistPosition);
