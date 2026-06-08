using Microsoft.EntityFrameworkCore;
using MeteorologicalHub.Domain.Entities;

namespace MeteorologicalHub.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Farm> Farms => Set<Farm>();
    public DbSet<Crop> Crops => Set<Crop>();

    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<WeatherStation> WeatherStations => Set<WeatherStation>();
    public DbSet<RainGauge> RainGauges => Set<RainGauge>();

    public DbSet<Measurement> Measurements => Set<Measurement>();
    public DbSet<InterpolatedRecord> InterpolatedRecords => Set<InterpolatedRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("postgis");

        // =========================
        // TABLE MAPPINGS
        // =========================

        modelBuilder.Entity<Farm>().ToTable("farms");
        modelBuilder.Entity<Crop>().ToTable("crops");
        modelBuilder.Entity<Measurement>().ToTable("measurements");
        modelBuilder.Entity<Equipment>().ToTable("equipments");
        modelBuilder.Entity<InterpolatedRecord>().ToTable("interpolated_records");

        // =========================
        // EQUIPMENT INHERITANCE
        // =========================

        modelBuilder.Entity<Equipment>()
            .HasDiscriminator<string>("equipment_type")
            .HasValue<WeatherStation>("WEATHER")
            .HasValue<RainGauge>("RAIN");

        // =========================
        // INDEXES
        // =========================

        modelBuilder.Entity<InterpolatedRecord>()
            .HasIndex(x => new
            {
                x.FarmId,
                x.CropId,
                x.DateTime
            });

        modelBuilder.Entity<Measurement>()
            .HasIndex(x => new
            {
                x.EquipmentId,
                x.DateTime
            });

        // =========================
        // ?? CRITICAL FIX: UTC HANDLING
        // =========================

        modelBuilder.Entity<Measurement>()
            .Property(x => x.DateTime)
            .HasColumnType("timestamp with time zone")
            .HasConversion(
                v => v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
            );

        modelBuilder.Entity<InterpolatedRecord>()
            .Property(x => x.DateTime)
            .HasColumnType("timestamp with time zone")
            .HasConversion(
                v => v.ToUniversalTime(),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
            );

    }
}