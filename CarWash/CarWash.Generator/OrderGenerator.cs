using System.Net.Http.Json;
using Bogus;
using CarWash.Contracts.Dto;

namespace CarWash.Generator;

internal sealed class OrderGenerator(HttpClient api)
{
    private readonly Faker _faker = new();
    private readonly Dictionary<int, DateTimeOffset> _boxAvailableFrom = [];
    private readonly Dictionary<int, DateTimeOffset> _vehicleAvailableFrom = [];

    public async Task<OrderEditDto?> GenerateAsync(CancellationToken cancellationToken)
    {
        OrderDto[] orders = await api.GetFromJsonAsync<OrderDto[]>("api/orders", cancellationToken) ?? [];
        VehicleDto[] vehicles = await api.GetFromJsonAsync<VehicleDto[]>("api/vehicles", cancellationToken) ?? [];
        ServiceDto[] services = await api.GetFromJsonAsync<ServiceDto[]>("api/services", cancellationToken) ?? [];
        var eligibleVehicles = vehicles
            .Where(vehicle => services.Any(service => service.Category == vehicle.Category))
            .ToArray();
        if (eligibleVehicles.Length == 0)
        {
            return null;
        }

        var vehicle = _faker.PickRandom(eligibleVehicles);
        var service = _faker.PickRandom(services.Where(service => service.Category == vehicle.Category));
        var boxNumber = _faker.Random.Int(1, 4);
        var durations = services.ToDictionary(service => service.Id, service => service.DurationMinutes);
        var start = orders
            .Where(order => order.BoxNumber == boxNumber || order.VehicleId == vehicle.Id)
            .Select(order => order.ServiceStartTime.AddMinutes(durations.GetValueOrDefault(order.ServiceId)))
            .Append(DateTimeOffset.UtcNow.AddMinutes(_faker.Random.Int(5, 15)))
            .Append(_boxAvailableFrom.GetValueOrDefault(boxNumber))
            .Append(_vehicleAvailableFrom.GetValueOrDefault(vehicle.Id))
            .Max();
        var end = start.AddMinutes(service.DurationMinutes);
        _boxAvailableFrom[boxNumber] = end;
        _vehicleAvailableFrom[vehicle.Id] = end;

        return new()
        {
            ClientId = vehicle.ClientId,
            VehicleId = vehicle.Id,
            ServiceId = service.Id,
            ServiceStartTime = start,
            BoxNumber = boxNumber
        };
    }
}
