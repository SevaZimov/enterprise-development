using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Text.Json;
using CarWash.Contracts.Crud;
using CarWash.Contracts.Dto;
using CarWash.Contracts.Messaging;
using CarWash.Domain;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace CarWash.Api.Messaging;

internal sealed class OrderConsumer(
    IConfiguration configuration,
    IServiceScopeFactory scopes,
    ILogger<OrderConsumer> logger) : BackgroundService
{
    private const int SaveAttempts = 3;
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);
    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ConnectionFactory? _connectionFactory = CreateConnectionFactory(configuration);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (_connectionFactory is null)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(_connectionFactory, stoppingToken);
            }
            catch (Exception error) when (error is BrokerUnreachableException or OperationInterruptedException or IOException or TimeoutException)
            {
                logger.LogWarning(error, "Ошибка подключения или канала RabbitMQ. Повтор через {Delay}.", _retryDelay);
            }

            await Task.Delay(_retryDelay, stoppingToken);
        }
    }

    private async Task ConsumeAsync(ConnectionFactory factory, CancellationToken stoppingToken)
    {
        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(
            OrderQueue.DeadLetterName, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueDeclareAsync(
            OrderQueue.Name, durable: true, exclusive: false, autoDelete: false, arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = OrderQueue.DeadLetterName
            },
            cancellationToken: stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

        var disconnected = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var consumer = new AsyncEventingBasicConsumer(channel);
        using var session = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        var sessionToken = session.Token;
        channel.ChannelShutdownAsync += (_, reason) =>
        {
            disconnected.TrySetResult(new AlreadyClosedException(reason));
            return Task.CompletedTask;
        };
        channel.CallbackExceptionAsync += (_, args) =>
        {
            disconnected.TrySetResult(args.Exception);
            return Task.CompletedTask;
        };
        consumer.UnregisteredAsync += (_, _) =>
        {
            disconnected.TrySetResult(null);
            return Task.CompletedTask;
        };
        consumer.ReceivedAsync += (_, delivery) => ProcessAsync(channel, delivery, sessionToken);

        try
        {
            await channel.BasicConsumeAsync(OrderQueue.Name, autoAck: false, consumer, stoppingToken);
            logger.LogInformation("Приём заказов из RabbitMQ запущен.");
            var reason = await disconnected.Task.WaitAsync(stoppingToken);
            if (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(reason, "Приём заказов прерван. Повтор через {Delay}.", _retryDelay);
            }
        }
        finally
        {
            await session.CancelAsync();
        }
    }

    private async Task ProcessAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken cancellationToken)
    {
        try
        {
            var order = JsonSerializer.Deserialize<OrderEditDto>(delivery.Body.Span, _jsonOptions)
                ?? throw new JsonException("Пустой заказ.");
            await SaveAsync(order, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception error)
        {
            if (error is JsonException or ValidationException or ResourceConflictException)
            {
                logger.LogWarning("Заказ из RabbitMQ отклонён. {Reason}", error.Message);
            }
            else
            {
                logger.LogError(error, "Не удалось сохранить заказ из RabbitMQ.");
            }

            await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false, cancellationToken);
            return;
        }

        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken);
    }

    private async Task SaveAsync(OrderEditDto order, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var orders = scope.ServiceProvider.GetRequiredService<ICrudService<OrderDto, OrderEditDto>>();
                await orders.CreateAsync(order, cancellationToken);
                return;
            }
            catch (Exception error) when (attempt < SaveAttempts && error is not ResourceConflictException &&
                (error is DbException or DbUpdateException or TimeoutException || error.InnerException is DbException))
            {
                logger.LogWarning(error, "Сбой MySQL. Попытка {Attempt} из {Total}.", attempt, SaveAttempts);
                await Task.Delay(_retryDelay, cancellationToken);
            }
        }
    }

    private static ConnectionFactory? CreateConnectionFactory(IConfiguration configuration)
    {
        if (!configuration.GetValue("Messaging:Enabled", true))
        {
            return null;
        }

        var connectionString = configuration.GetConnectionString("rabbitmq");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Строка подключения к RabbitMQ не задана. Запусти CarWash.AppHost.");
        }

        return new()
        {
            Uri = new(connectionString),
            AutomaticRecoveryEnabled = false
        };
    }
}
