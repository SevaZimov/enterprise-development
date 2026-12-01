using CarWash.Domain;
using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;

namespace CarWash.Infrastructure.MySql;

/// <summary>Таблицы автомойки в MySQL.</summary>
public sealed class CarWashDbContext(DbContextOptions<CarWashDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasCharSet("utf8mb4");
        MySQLModelBuilderExtensions.UseCollation(model, "utf8mb4_bin");

        var client = model.Entity<Client>();
        client.Property(item => item.FullName).HasMaxLength(200);
        client.Property(item => item.PhoneNumber).HasMaxLength(25);

        var vehicle = model.Entity<Vehicle>();
        vehicle.Property(item => item.GovNumber).HasMaxLength(20);
        vehicle.Property(item => item.Brand).HasMaxLength(100);
        vehicle.HasIndex(item => item.GovNumber).IsUnique();
        vehicle.HasOne<Client>().WithMany().HasForeignKey(item => item.ClientId).OnDelete(DeleteBehavior.Restrict);

        var service = model.Entity<Service>();
        service.Property(item => item.Name).HasMaxLength(200);
        service.Property(item => item.Price).HasPrecision(12, 2);

        var order = model.Entity<Order>();
        order.Property(item => item.ServiceStartTime)
            .HasConversion(
                time => time.UtcDateTime,
                time => new DateTimeOffset(time.Ticks, TimeSpan.Zero))
            .HasColumnType("datetime(6)");
        order.HasOne<Client>().WithMany().HasForeignKey(item => item.ClientId).OnDelete(DeleteBehavior.Restrict);
        order.HasOne<Vehicle>().WithMany().HasForeignKey(item => item.VehicleId).OnDelete(DeleteBehavior.Restrict);
        order.HasOne<Service>().WithMany().HasForeignKey(item => item.ServiceId).OnDelete(DeleteBehavior.Restrict);
        order.HasIndex(item => new { item.BoxNumber, item.ServiceStartTime });

        var seed = new CarWashSeed();
        client.HasData(seed.Clients);
        vehicle.HasData(seed.Vehicles);
        service.HasData(seed.Services);
        order.HasData(seed.Orders);
    }
}
