using CarWash.Contracts.Analytics;
using CarWash.Contracts.Dto;

namespace CarWash.Application.Services;

/// <summary>Подставляет текущее время для отчёта о загрузке.</summary>
public sealed class AnalyticsService(IAnalyticsRepository repository, TimeProvider clock) : IAnalyticsService
{
    public Task<IReadOnlyList<TopClientDto>> GetTopClientsAsync(CancellationToken cancellationToken)
    {
        return repository.GetTopClientsAsync(cancellationToken);
    }

    public Task<IReadOnlyList<VehicleDto>> GetVehiclesInWashAsync(DateTimeOffset? at, CancellationToken cancellationToken)
    {
        return repository.GetVehiclesInWashAsync(at ?? clock.GetUtcNow(), cancellationToken);
    }

    public Task<IReadOnlyList<TopServiceDto>> GetTopServicesAsync(CancellationToken cancellationToken)
    {
        return repository.GetTopServicesAsync(cancellationToken);
    }

    public Task<BoxAvailabilityDto> GetBoxAvailabilityAsync(int boxNumber, CancellationToken cancellationToken)
    {
        return repository.GetBoxAvailabilityAsync(boxNumber, cancellationToken);
    }

    public Task<IReadOnlyList<ServiceRevenueDto>> GetRevenueAsync(CancellationToken cancellationToken)
    {
        return repository.GetRevenueAsync(cancellationToken);
    }
}
