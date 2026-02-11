using IncidentMind.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace IncidentMind.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<IncidentEvent> IncidentEvents => Set<IncidentEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.DisplayName).HasMaxLength(200);
        });

        modelBuilder.Entity<Incident>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Key).HasMaxLength(50);
            e.Property(x => x.Title).HasMaxLength(300);
            e.Property(x => x.Environment).HasMaxLength(50);
            e.HasOne(x => x.Service)
                .WithMany(s => s.Incidents)
                .HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<IncidentEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Type).HasMaxLength(100);
            e.Property(x => x.Actor).HasMaxLength(200);
            e.HasOne(x => x.Incident)
                .WithMany(i => i.Events)
                .HasForeignKey(x => x.IncidentId);
        });
    }
}

