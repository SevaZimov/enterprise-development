using System.Text.Json;

namespace CarWash.Generator;

internal sealed class GeneratorWorker(
    OrderGenerator generator,
    OrderPublisher publisher,
    ILogger<GeneratorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var order = await generator.GenerateAsync(stoppingToken);
                if (order is null)
                {
                    logger.LogWarning("Нет автомобилей с подходящими услугами");
                }
                else
                {
                    await publisher.PublishAsync(order, stoppingToken);
                    logger.LogInformation("Отправлен заказ для автомобиля {VehicleId} на {Start}, бокс {Box}",
                        order.VehicleId, order.ServiceStartTime, order.BoxNumber);
                }
            }
            catch (Exception error) when (error is HttpRequestException or JsonException)
            {
                logger.LogWarning(error, "Не удалось получить данные автомойки");
            }
            catch (OperationCanceledException error) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(error, "API автомойки не ответил вовремя");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
