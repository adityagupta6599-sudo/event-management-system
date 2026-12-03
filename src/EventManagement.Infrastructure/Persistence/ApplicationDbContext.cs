using EventManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace EventManagement.Infrastructure.Persistence;
public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Notification> Notifications => Set<Notification>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Event>(b => { b.HasKey(x => x.Id); b.Property(x => x.Title).HasMaxLength(200).IsRequired(); b.Property(x => x.Description).HasMaxLength(4000); b.Property(x => x.Venue).HasMaxLength(300).IsRequired(); b.Property(x => x.OrganiserId).HasMaxLength(450).IsRequired(); b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20); b.Property(x => x.Category).HasConversion<string>().HasMaxLength(30); b.Property(x => x.RowVersion).IsRowVersion(); b.HasIndex(x => new { x.Status, x.StartDateTime }); b.HasIndex(x => x.OrganiserId); b.HasQueryFilter(x => !x.IsDeleted); });
        builder.Entity<Booking>(b => { b.HasKey(x => x.Id); b.Property(x => x.UserId).HasMaxLength(450).IsRequired(); b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20); b.HasOne(x => x.Event).WithMany(x => x.Bookings).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade); b.HasIndex(x => new { x.EventId, x.UserId, x.Status }); b.HasIndex(x => new { x.EventId, x.Status, x.WaitlistPosition }); b.HasIndex(x => new { x.EventId, x.UserId }).IsUnique().HasFilter("[Status] <> 'Cancelled'"); });
        builder.Entity<Notification>(b => { b.HasKey(x => x.Id); b.Property(x => x.UserId).HasMaxLength(450).IsRequired(); b.Property(x => x.Type).HasMaxLength(80).IsRequired(); b.Property(x => x.Message).HasMaxLength(2000).IsRequired(); b.HasIndex(x => new { x.UserId, x.CreatedAt }); });
    }
}
