using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
namespace EventManagement.Application.Abstractions;
public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id, bool tracked = false, CancellationToken ct = default);
    Task<PagedResult<EventDto>> SearchAsync(int page, int pageSize, string? search, EventCategory? category, DateTime? from, DateTime? to, EventStatus? status, bool publishedOnly, string? organiserId, CancellationToken ct = default);
    Task AddAsync(Event entity, CancellationToken ct = default);
    Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default);
    Task<int> CountWaitlistedAsync(int eventId, CancellationToken ct = default);
    Task<int?> GetWaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default);
    Task<IReadOnlyList<ParticipantDto>> GetParticipantsAsync(int eventId, CancellationToken ct = default);
    Task<bool> IsOwnerAsync(int eventId, string organiserId, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(int eventId, CancellationToken ct = default);
}
public interface IBookingRepository
{
    Task<Booking?> GetActiveAsync(int eventId, string userId, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetActiveByEventAsync(int eventId, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetByUserAsync(string userId, CancellationToken ct = default);
    Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Booking booking, CancellationToken ct = default);
}
public interface IUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct = default); Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default); }
public interface IUnitOfWorkTransaction : IDisposable { Task CommitAsync(CancellationToken ct = default); }
public interface IBookingService { Task<BookingDto> BookAsync(int eventId, string userId, CancellationToken ct = default); Task CancelAsync(int bookingId, string userId, bool isAdmin, CancellationToken ct = default); Task<IReadOnlyList<BookingDto>> HistoryAsync(string userId, CancellationToken ct = default); Task<IReadOnlyList<ParticipantDto>> EventBookingsAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default); Task<int?> WaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default); }
public interface IEventService
{
    Task<PagedResult<EventDto>> SearchAsync(int page, int pageSize, string? search, EventCategory? category, DateTime? from, DateTime? to, EventStatus? status, bool publishedOnly, string? organiserId, CancellationToken ct = default);
    Task<EventDto> CreateAsync(CreateEventRequest request, string organiserId, CancellationToken ct = default);
    Task<EventDto> UpdateAsync(int id, UpdateEventRequest request, string actorId, bool isAdmin, CancellationToken ct = default);
    Task<EventDto> ChangeStatusAsync(int id, EventStatus status, string actorId, bool isAdmin, CancellationToken ct = default);
    Task<EventDto> GetAsync(int id, string? actorId, bool isAdmin, bool participant, CancellationToken ct = default);
    Task DeleteAsync(int id, string actorId, bool isAdmin, CancellationToken ct = default);
    Task<IReadOnlyList<ParticipantDto>> ParticipantsAsync(int id, string actorId, bool isAdmin, CancellationToken ct = default);
    Task<int?> WaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default);
}
public record UserDto(string Id, string? Email, string? DisplayName, bool IsActive, IReadOnlyList<string> Roles);
public interface IUserService { Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct = default); Task<UserDto> GetAsync(string id, CancellationToken ct = default); Task ChangeRoleAsync(string id, string role, CancellationToken ct = default); Task SetActiveAsync(string id, bool active, CancellationToken ct = default); }
public interface IUserRepository { Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct = default); Task<UserDto> GetAsync(string id, CancellationToken ct = default); Task ChangeRoleAsync(string id, string role, CancellationToken ct = default); Task SetActiveAsync(string id, bool active, CancellationToken ct = default); }
public interface IReportService { Task<DashboardDto> DashboardAsync(string actorId, bool isAdmin, CancellationToken ct = default); Task<string> ParticipantsCsvAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default); }
public interface IReportRepository { Task<DashboardDto> DashboardAsync(string actorId, bool isAdmin, CancellationToken ct = default); Task<IReadOnlyList<ParticipantDto>> ParticipantsAsync(int eventId, CancellationToken ct = default); Task<bool> EventInScopeAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default); }
public interface IEmailService { Task SendAsync(string to, string subject, string body, CancellationToken ct = default); }
public interface INotificationService { Task BookingConfirmedAsync(string userId, Event entity, CancellationToken ct = default); Task WaitlistPromotedAsync(string userId, Event entity, CancellationToken ct = default); Task EventReminderAsync(string userId, Event entity, CancellationToken ct = default); }
