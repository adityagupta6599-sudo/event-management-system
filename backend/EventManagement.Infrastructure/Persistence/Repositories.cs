using EventManagement.Application.Abstractions;
using EventManagement.Application.DTOs;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
namespace EventManagement.Infrastructure.Persistence;
public sealed class EventRepository(ApplicationDbContext db) : IEventRepository
{
    public Task<Event?> GetByIdAsync(int id, bool tracked = false, CancellationToken ct = default) { var q = db.Events.AsQueryable(); if (!tracked) q = q.AsNoTracking(); return q.FirstOrDefaultAsync(x => x.Id == id, ct); }
    public async Task<PagedResult<EventDto>> SearchAsync(int page, int pageSize, string? search, EventCategory? category, DateTime? from, DateTime? to, EventStatus? status, bool publishedOnly, string? organiserId, CancellationToken ct = default)
    {
        var q = db.Events.AsNoTracking().AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Title.Contains(search) || x.Description.Contains(search) || x.Venue.Contains(search)); if (publishedOnly) q = q.Where(x => x.Status == EventStatus.Published); if (category.HasValue) q = q.Where(x => x.Category == category); if (status.HasValue && !publishedOnly) q = q.Where(x => x.Status == status); if (from.HasValue) q = q.Where(x => x.StartDateTime >= from); if (to.HasValue) q = q.Where(x => x.StartDateTime <= to); if (organiserId is not null) q = q.Where(x => x.OrganiserId == organiserId);
        var count = await q.CountAsync(ct); var rows = await q.OrderBy(x => x.StartDateTime).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new EventDto(x.Id, x.Title, x.Description, x.Category, x.Venue, x.StartDateTime, x.EndDateTime, x.Capacity, x.Bookings.Count(b => b.Status == BookingStatus.Confirmed), x.Bookings.Count(b => b.Status == BookingStatus.Waitlisted), x.Status, x.OrganiserId)).ToListAsync(ct); return new(rows, page, pageSize, count);
    }
    public Task AddAsync(Event entity, CancellationToken ct = default) => db.Events.AddAsync(entity, ct).AsTask();
    public Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default) => db.Bookings.CountAsync(x => x.EventId == eventId && x.Status == BookingStatus.Confirmed, ct);
    public Task<int> CountWaitlistedAsync(int eventId, CancellationToken ct = default) => db.Bookings.CountAsync(x => x.EventId == eventId && x.Status == BookingStatus.Waitlisted, ct);
    public Task<int?> GetWaitlistPositionAsync(int eventId, string userId, CancellationToken ct = default) => db.Bookings.Where(x => x.EventId == eventId && x.UserId == userId && x.Status == BookingStatus.Waitlisted).Select(x => (int?)x.WaitlistPosition).FirstOrDefaultAsync(ct);
    public async Task<IReadOnlyList<ParticipantDto>> GetParticipantsAsync(int eventId, CancellationToken ct = default) => await db.Bookings.Where(x => x.EventId == eventId && x.Status != BookingStatus.Cancelled).Join(db.Users, b => b.UserId, u => u.Id, (b, u) => new ParticipantDto(u.Id, u.DisplayName ?? u.UserName ?? "Participant", u.Email ?? "", b.Status, b.CreatedAt, b.WaitlistPosition)).OrderBy(x => x.WaitlistPosition == 0 ? int.MinValue : x.WaitlistPosition).ThenBy(x => x.CreatedAt).ToListAsync(ct);
    public Task<bool> IsOwnerAsync(int eventId, string organiserId, CancellationToken ct = default) => db.Events.AnyAsync(x => x.Id == eventId && x.OrganiserId == organiserId, ct);
    public async Task<bool> SoftDeleteAsync(int eventId, CancellationToken ct = default) { var entity = await db.Events.FirstOrDefaultAsync(x => x.Id == eventId, ct); if (entity is null) return false; entity.SoftDelete(); return true; }
}
public sealed class BookingRepository(ApplicationDbContext db) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default) => db.Bookings.Include(x => x.Event).FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<Booking?> GetActiveAsync(int eventId, string userId, CancellationToken ct = default) => db.Bookings.Include(x => x.Event).FirstOrDefaultAsync(x => x.EventId == eventId && x.UserId == userId && x.Status != BookingStatus.Cancelled, ct);
    public async Task<IReadOnlyList<Booking>> GetActiveByEventAsync(int eventId, CancellationToken ct = default) => await db.Bookings.Include(x => x.Event).Where(x => x.EventId == eventId && x.Status != BookingStatus.Cancelled).ToListAsync(ct);
    public async Task<IReadOnlyList<Booking>> GetByUserAsync(string userId, CancellationToken ct = default) => await db.Bookings.Include(x => x.Event).Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    public Task AddAsync(Booking booking, CancellationToken ct = default) => db.Bookings.AddAsync(booking, ct).AsTask();
}
public sealed class UnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default) => new EfUnitOfWorkTransaction(await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct));
}
public sealed class EfUnitOfWorkTransaction(Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct = default) => transaction.CommitAsync(ct);
    public void Dispose() => transaction.Dispose();
}
public sealed class UserRepository(UserManager<ApplicationUser> users, RoleManager<Microsoft.AspNetCore.Identity.IdentityRole> roles) : IUserRepository
{
    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken ct = default)
    {
        var result = new List<UserDto>(); foreach (var user in await users.Users.AsNoTracking().ToListAsync(ct)) result.Add(new(user.Id, user.Email, user.DisplayName, user.IsActive, (await users.GetRolesAsync(user)).ToArray())); return result;
    }
    public async Task<UserDto> GetAsync(string id, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(id) ?? throw new KeyNotFoundException("User not found."); return new(user.Id, user.Email, user.DisplayName, user.IsActive, (await users.GetRolesAsync(user)).ToArray());
    }
    public async Task ChangeRoleAsync(string id, string role, CancellationToken ct = default)
    {
        if (!await roles.RoleExistsAsync(role)) throw new EventManagement.Domain.Exceptions.DomainException("Unknown role.");
        var user = await users.FindByIdAsync(id) ?? throw new KeyNotFoundException("User not found."); var current = await users.GetRolesAsync(user);
        var added = await users.AddToRoleAsync(user, role); if (!added.Succeeded) throw new InvalidOperationException(string.Join("; ", added.Errors.Select(x => x.Description)));
        var remove = current.Where(x => x != role).ToArray(); if (remove.Length > 0) { var removed = await users.RemoveFromRolesAsync(user, remove); if (!removed.Succeeded) throw new InvalidOperationException(string.Join("; ", removed.Errors.Select(x => x.Description))); }
    }
    public async Task SetActiveAsync(string id, bool active, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(id) ?? throw new KeyNotFoundException("User not found."); user.IsActive = active; var result = await users.UpdateAsync(user); if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
    }
}
public sealed class ReportRepository(ApplicationDbContext db) : IReportRepository
{
    private IQueryable<Event> Scope(string actorId, bool isAdmin) => isAdmin ? db.Events.AsNoTracking() : db.Events.AsNoTracking().Where(e => e.OrganiserId == actorId);
    public async Task<DashboardDto> DashboardAsync(string actorId, bool isAdmin, CancellationToken ct = default)
    {
        var q = Scope(actorId, isAdmin); var ids = q.Select(x => x.Id);
        var total = await q.CountAsync(ct); var published = await q.CountAsync(x => x.Status == EventStatus.Published, ct);
        var confirmed = await db.Bookings.CountAsync(x => ids.Contains(x.EventId) && x.Status == BookingStatus.Confirmed, ct);
        var participants = await db.Bookings.Where(x => ids.Contains(x.EventId) && x.Status == BookingStatus.Confirmed).Select(x => x.UserId).Distinct().CountAsync(ct);
        var upcoming = await q.Where(x => x.Status == EventStatus.Published && x.StartDateTime > DateTime.UtcNow).OrderBy(x => x.StartDateTime).Take(8).Select(x => new UpcomingEventDto(x.Id, x.Title, x.StartDateTime, x.Venue)).ToListAsync(ct);
        var perEvent = await q.Select(x => new EventBookingSummaryDto(x.Id, x.Title, x.Capacity, x.Bookings.Count(b => b.Status == BookingStatus.Confirmed), x.Bookings.Count(b => b.Status == BookingStatus.Waitlisted))).ToListAsync(ct);
        var categories = await q.GroupBy(x => x.Category).Select(g => new { Category = g.Key.ToString(), Ids = g.Select(e => e.Id) }).ToListAsync(ct);
        var categoryStats = new List<CategoryBookingDto>(); foreach (var category in categories) categoryStats.Add(new(category.Category, await db.Bookings.CountAsync(b => category.Ids.Contains(b.EventId) && b.Status == BookingStatus.Confirmed, ct)));
        var utilisation = perEvent.Select(e => new UtilisationDto(e.Id, e.Title, e.Capacity == 0 ? 0 : Math.Round(e.Confirmed * 100d / e.Capacity, 1))).ToArray();
        return new DashboardDto(total, published, confirmed, participants, upcoming, perEvent, categoryStats, utilisation);
    }
    public async Task<IReadOnlyList<ParticipantDto>> ParticipantsAsync(int eventId, CancellationToken ct = default) => await db.Bookings.Where(x => x.EventId == eventId && x.Status != BookingStatus.Cancelled).Join(db.Users, b => b.UserId, u => u.Id, (b, u) => new ParticipantDto(u.Id, u.DisplayName ?? u.UserName ?? "Participant", u.Email ?? "", b.Status, b.CreatedAt, b.WaitlistPosition)).OrderBy(x => x.Status).ThenBy(x => x.WaitlistPosition).ToListAsync(ct);
    public Task<bool> EventInScopeAsync(int eventId, string actorId, bool isAdmin, CancellationToken ct = default) => Scope(actorId, isAdmin).AnyAsync(x => x.Id == eventId, ct);
}
