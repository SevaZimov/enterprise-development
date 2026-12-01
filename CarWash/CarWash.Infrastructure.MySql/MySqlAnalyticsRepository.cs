using CarWash.Contracts.Analytics;
using CarWash.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace CarWash.Infrastructure.MySql;

/// <summary>Считает отчёты в MySQL.</summary>
public sealed class MySqlAnalyticsRepository(CarWashDbContext context) : IAnalyticsRepository
{
    public async Task<IReadOnlyList<TopClientDto>> GetTopClientsAsync(CancellationToken cancellationToken)
    {
        var ranking =
            from order in context.Orders
            join client in context.Clients on order.ClientId equals client.Id
            group order by new { client.Id, client.FullName } into visits
            orderby visits.Count() descending, visits.Key.FullName, visits.Key.Id
            select new TopClientDto(visits.Key.Id, visits.Key.FullName, visits.Count());

        return await ranking.Take(5).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VehicleDto>> GetVehiclesInWashAsync(DateTimeOffset time, CancellationToken cancellationToken)
    {
        var utc = time.UtcDateTime;
        return await context.Database.SqlQuery<VehicleDto>($"""
            SELECT v.Id, v.ClientId, v.GovNumber, v.Brand, v.Category
            FROM Vehicles v
            JOIN (
                SELECT o.VehicleId, MIN(o.Id) AS FirstOrder
                FROM Orders o
                JOIN Services s ON s.Id = o.ServiceId
                WHERE o.ServiceStartTime <= {utc}
                    AND DATE_ADD(o.ServiceStartTime, INTERVAL s.DurationMinutes MINUTE) > {utc}
                GROUP BY o.VehicleId
            ) active ON active.VehicleId = v.Id
            ORDER BY active.FirstOrder
            """).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TopServiceDto>> GetTopServicesAsync(CancellationToken cancellationToken)
    {
        var ranking =
            from order in context.Orders
            join service in context.Services on order.ServiceId equals service.Id
            group order by new { service.Id, service.Name } into usage
            orderby usage.Count() descending, usage.Key.Name, usage.Key.Id
            select new TopServiceDto(usage.Key.Id, usage.Key.Name, usage.Count());

        return await ranking.Take(5).ToListAsync(cancellationToken);
    }

    public async Task<BoxAvailabilityDto> GetBoxAvailabilityAsync(int boxNumber, CancellationToken cancellationToken)
    {
        var ends = await context.Database.SqlQuery<DateTime?>($"""
            SELECT MAX(DATE_ADD(o.ServiceStartTime, INTERVAL s.DurationMinutes MINUTE)) AS `Value`
            FROM Orders o
            JOIN Services s ON s.Id = o.ServiceId
            WHERE o.BoxNumber = {boxNumber}
            """).ToListAsync(cancellationToken);
        var end = ends.Single();
        return new(boxNumber, end is { } time ? new DateTimeOffset(time.Ticks, TimeSpan.Zero) : null);
    }

    public async Task<IReadOnlyList<ServiceRevenueDto>> GetRevenueAsync(CancellationToken cancellationToken)
    {
        return await context.Services
            .OrderBy(service => service.Id)
            .Select(service => new ServiceRevenueDto(
                service.Id,
                service.Name,
                service.Price * context.Orders.Count(order => order.ServiceId == service.Id)))
            .ToListAsync(cancellationToken);
    }
}
