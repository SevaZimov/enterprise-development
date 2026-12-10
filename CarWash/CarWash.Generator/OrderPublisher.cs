using System.Net.Sockets;
using System.Text.Json;
using CarWash.Contracts.Dto;
using CarWash.Contracts.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace CarWash.Generator;

internal sealed class OrderPublisher(ConnectionFactory factory, ILogger<OrderPublisher> logger) : IAsyncDisposable
{
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(5);
    private static readonly CreateChannelOptions _confirmOptions = new(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled: true);
    private IConnection? _connection;
    private IChannel? _channel;

    public async Task PublishAsync(OrderEditDto order, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(order, JsonSerializerOptions.Web);
        BasicProperties properties = new()
        {
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString("N"),
            Persistent = true
        };

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var attempt = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            attempt.CancelAfter(TimeSpan.FromSeconds(15));

            try
            {
                _connection ??= await factory.CreateConnectionAsync(attempt.Token);
                _channel ??= await _connection.CreateChannelAsync(_confirmOptions, attempt.Token);
                await _channel.BasicPublishAsync(
                    exchange: "", routingKey: OrderQueue.Name, mandatory: true,
                    basicProperties: properties, body: body, cancellationToken: attempt.Token);
                return;
            }
            catch (Exception error) when (!cancellationToken.IsCancellationRequested
                && error is BrokerUnreachableException or OperationInterruptedException or PublishException
                    or IOException or SocketException or TimeoutException or OperationCanceledException)
            {
                logger.LogWarning(error, "Повторяем отправку заказа {MessageId} в RabbitMQ", properties.MessageId);
                await DisposeAsync();
                await Task.Delay(_retryDelay, cancellationToken);
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_channel is not null)
            {
                await _channel.DisposeAsync();
            }
        }
        finally
        {
            _channel = null;
            var connection = _connection;
            _connection = null;
            if (connection is not null)
            {
                await connection.DisposeAsync();
            }
        }
    }
}
