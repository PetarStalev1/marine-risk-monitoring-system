using MaritimeRisk.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaritimeRisk.Infrastructure.Data;

public class MaritimeDbContext : DbContext
{
    public MaritimeDbContext(DbContextOptions<MaritimeDbContext> options) : base(options) { }

    public DbSet<Zone> Zones { get; set; }
    public DbSet<WeatherSnapshot> WeatherSnapshots { get; set; }
    public DbSet<RiskProfile> RiskProfiles { get; set; }
    public DbSet<RiskAssessmentLog> RiskAssessmentLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Zone>(e =>
        {
            e.HasKey(z => z.Id);
            e.Property(z => z.Name).IsRequired().HasMaxLength(100);
            e.Property(z => z.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<WeatherSnapshot>(e =>
        {
            e.HasKey(w => w.Id);
            e.HasOne(w => w.Zone)
             .WithOne(z => z.WeatherSnapshot)
             .HasForeignKey<WeatherSnapshot>(w => w.ZoneId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RiskProfile>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<RiskAssessmentLog>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasOne(r => r.Zone)
             .WithMany(z => z.RiskLogs)
             .HasForeignKey(r => r.ZoneId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(r => new { r.ZoneId, r.AssessedAt });
        });
    }
}