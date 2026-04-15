using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

public class AppDbContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> Profiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 🔹 Event Fluent API
        modelBuilder.Entity<Event>()
            .HasOne(e => e.ParentEvent)
            .WithMany(e => e.Sessions)
            .HasForeignKey(e => e.ParentEventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Event>()
            .HasOne(e => e.Organizer)
            .WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizerId);

        // 🔹 Registration (Composite Key)
        modelBuilder.Entity<Registration>()
            .HasKey(r => new { r.AttendeeId, r.EventId });

        // 🔹 Owned Address
        modelBuilder.Entity<Attendee>()
            .OwnsOne(a => a.Address);

        // 🔹 Separate Config
        modelBuilder.ApplyConfiguration(new AttendeeConfig());
        modelBuilder.ApplyConfiguration(new BadgeConfig());
        modelBuilder.ApplyConfiguration(new RegistrationConfig());
    }
}