using System.Text.Json;
using System.Text.Json.Serialization;
using CarWash.Contracts.Dto;

namespace CarWash.Client.Services;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ClientDto[]))]
[JsonSerializable(typeof(VehicleDto[]))]
[JsonSerializable(typeof(ServiceDto[]))]
[JsonSerializable(typeof(OrderDto[]))]
[JsonSerializable(typeof(ClientEditDto))]
[JsonSerializable(typeof(VehicleEditDto))]
[JsonSerializable(typeof(ServiceEditDto))]
[JsonSerializable(typeof(OrderEditDto))]
[JsonSerializable(typeof(TopClientDto[]))]
[JsonSerializable(typeof(TopServiceDto[]))]
[JsonSerializable(typeof(ServiceRevenueDto[]))]
[JsonSerializable(typeof(BoxAvailabilityDto))]
[JsonSerializable(typeof(ApiProblem))]
internal sealed partial class CarWashJsonContext : JsonSerializerContext;

internal sealed record ApiProblem(string? Title, Dictionary<string, string[]>? Errors);
