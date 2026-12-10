using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CarWash.Contracts.Dto;
using CarWash.Contracts.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace CarWash.Api.Tests;

[Collection("MySQL")]
public class OrderMessagingTests
{
    [Fact(SkipUnless = nameof(MySqlApiFactory.IsMessagingConfigured), SkipType = typeof(MySqlApiFactory), Skip = "Нужны тестовые MySQL и RabbitMQ.")]
    public async Task OrderFromRabbitMqIsSaved()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        var token = timeout.Token;

        await using var api = new MySqlApiFactory(enableMessaging: true);
        using var client = api.CreateClient();
        var orders = await client.GetFromJsonAsync<List<OrderDto>>("/api/orders", token);
        Assert.NotNull(orders);

        OrderEditDto request = new()
        {
            ClientId = 1,
            VehicleId = 1,
            ServiceId = 1,
            ServiceStartTime = orders.Max(order => order.ServiceStartTime).AddDays(1),
            BoxNumber = 1
        };
        ConnectionFactory connectionFactory = new() { Uri = new(MySqlApiFactory.RabbitMqConnection!) };
        await using var connection = await connectionFactory.CreateConnectionAsync(token);
        await using var channel = await connection.CreateChannelAsync(new(true, true), token);

        var body = JsonSerializer.SerializeToUtf8Bytes(request, JsonSerializerOptions.Web);
        while (true)
        {
            try
            {
                await channel.BasicPublishAsync("", OrderQueue.Name, mandatory: true,
                    new BasicProperties { Persistent = true, ContentType = "application/json" }, body, token);
                break;
            }
            catch (PublishException exception) when (exception.IsReturn)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(200), token);
            }
        }

        OrderDto? saved;
        do
        {
            orders = await client.GetFromJsonAsync<List<OrderDto>>("/api/orders", token);
            saved = orders?.SingleOrDefault(order => order.ServiceStartTime == request.ServiceStartTime);
            if (saved is null)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(200), token);
            }
        } while (saved is null);

        using var removed = await client.DeleteAsync($"/api/orders/{saved.Id}", token);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(request.ClientId, saved.ClientId);
        Assert.Equal(request.VehicleId, saved.VehicleId);
        Assert.Equal(request.ServiceId, saved.ServiceId);
        Assert.Equal(request.BoxNumber, saved.BoxNumber);
    }
}
