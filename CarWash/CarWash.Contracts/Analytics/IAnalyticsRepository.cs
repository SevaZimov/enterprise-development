using CarWash.Contracts.Dto;

namespace CarWash.Contracts.Analytics;

/// <summary>Читает готовые результаты отчётов.</summary>
public interface IAnalyticsRepository
{
    /// <summary>Пять клиентов по числу визитов.</summary>
    public Task<IReadOnlyList<TopClientDto>> GetTopClientsAsync(CancellationToken cancellationToken);

    /// <summary>Машины, которые обслуживаются в указанный момент.</summary>
    public Task<IReadOnlyList<VehicleDto>> GetVehiclesInWashAsync(DateTimeOffset time, CancellationToken cancellationToken);

    /// <summary>Пять услуг по числу заказов.</summary>
    public Task<IReadOnlyList<TopServiceDto>> GetTopServicesAsync(CancellationToken cancellationToken);

    /// <summary>Конец последней записи в боксе.</summary>
    public Task<BoxAvailabilityDto> GetBoxAvailabilityAsync(int boxNumber, CancellationToken cancellationToken);

    /// <summary>Выручка, включая услуги без заказов.</summary>
    public Task<IReadOnlyList<ServiceRevenueDto>> GetRevenueAsync(CancellationToken cancellationToken);
}
