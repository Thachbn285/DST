using DoEvent.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DoEvent.Infrastructure.Data;

public class DoEventDbContext : DbContext
{
    public DoEventDbContext(DbContextOptions<DoEventDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<EventCategory> EventCategories { get; set; } = null!;
    public DbSet<Venue> Venues { get; set; } = null!;
    public DbSet<Organizer> Organizers { get; set; } = null!;
    public DbSet<Ticket> Tickets { get; set; } = null!;
    public DbSet<Registration> Registrations { get; set; } = null!;
    public DbSet<Attendee> Attendees { get; set; } = null!;
    public DbSet<Speaker> Speakers { get; set; } = null!;
    public DbSet<Sponsor> Sponsors { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Category).WithMany().HasForeignKey(e => e.CategoryId);
            entity.HasOne(e => e.Venue).WithMany().HasForeignKey(e => e.VenueId);
            entity.HasOne(e => e.Organizer).WithMany().HasForeignKey(e => e.OrganizerId);
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasOne(r => r.Event).WithMany(e => e.Registrations).HasForeignKey(r => r.EventId);
            entity.HasOne(r => r.Attendee).WithMany().HasForeignKey(r => r.AttendeeId);
            entity.HasOne(r => r.Ticket).WithMany().HasForeignKey(r => r.TicketId);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.HasOne(t => t.Event).WithMany(e => e.Tickets).HasForeignKey(t => t.EventId);
        });
    }
}
