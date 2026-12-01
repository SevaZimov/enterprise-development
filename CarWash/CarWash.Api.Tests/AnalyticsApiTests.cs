using System.Net.Http.Json;
using CarWash.Contracts.Dto;

namespace CarWash.Api.Tests;

/// <summary>Проверяет отчёты на реальной базе.</summary>
[Collection("MySQL")]
public class AnalyticsApiTests
{
    [Fact(SkipUnless = nameof(MySqlApiFactory.IsConfigured), SkipType = typeof(MySqlApiFactory), Skip = "Нужна тестовая база MySQL.")]
    public async Task ReportsMatchSeedData()
    {
        var token = TestContext.Current.CancellationToken;
        await using var factory = new MySqlApiFactory();
        using var client = factory.CreateClient();

        var topClients = await client.GetFromJsonAsync<List<TopClientDto>>("/api/analytics/top-clients", token);
        var topServices = await client.GetFromJsonAsync<List<TopServiceDto>>("/api/analytics/top-services", token);
        var vehicles = await client.GetFromJsonAsync<List<VehicleDto>>(
            "/api/analytics/vehicles-in-wash?at=2026-09-14T10%3A00%3A00%2B04%3A00", token);
        var box = await client.GetFromJsonAsync<BoxAvailabilityDto>("/api/analytics/boxes/1/availability", token);
        var emptyBox = await client.GetFromJsonAsync<BoxAvailabilityDto>("/api/analytics/boxes/999/availability", token);
        var revenue = await client.GetFromJsonAsync<List<ServiceRevenueDto>>("/api/analytics/service-revenue", token);

        Assert.NotNull(topClients);
        Assert.NotNull(topServices);
        Assert.NotNull(vehicles);
        Assert.NotNull(box);
        Assert.NotNull(emptyBox);
        Assert.NotNull(revenue);

        Assert.Equal([1, 2, 3, 5, 6], topClients.Select(item => item.ClientId));
        Assert.Equal([3, 2, 2, 1, 1], topClients.Select(item => item.VisitCount));
        Assert.Equal([1, 4, 6, 3, 7], topServices.Select(item => item.ServiceId));
        Assert.Equal([3, 2, 2, 1, 1], topServices.Select(item => item.UsageCount));
        Assert.Equal([8, 5, 3, 4], vehicles.Select(vehicle => vehicle.Id));
        Assert.Equal(new DateTimeOffset(2026, 9, 14, 7, 30, 0, TimeSpan.Zero), box.FreeFrom);
        Assert.Null(emptyBox.FreeFrom);
        Assert.Equal([1800m, 800m, 1500m, 2400m, 0m, 800m, 700m, 0m, 0m, 0m], revenue.Select(item => item.Revenue));
    }
}
