using CarWash.Api.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MySql.Data.MySqlClient;

namespace CarWash.Api.Tests;

/// <summary>Запускает API с отдельной тестовой базой.</summary>
public sealed class MySqlApiFactory(bool enableMessaging = false) : WebApplicationFactory<ServicesController>
{
    public static bool IsConfigured => !string.IsNullOrWhiteSpace(TestConnection);

    public static bool IsMessagingConfigured => IsConfigured && !string.IsNullOrWhiteSpace(RabbitMqConnection);

    internal static string? RabbitMqConnection => Environment.GetEnvironmentVariable("CARWASH_TEST_RABBITMQ");

    private static string? TestConnection => Environment.GetEnvironmentVariable("CARWASH_TEST_CONNECTION");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connection = new MySqlConnectionStringBuilder(TestConnection);
        if (!connection.Database.StartsWith("carwash_test", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Для тестов укажи отдельную базу с именем carwash_test или carwash_test_…");
        }

        builder.UseSetting("ConnectionStrings:carwash", connection.ConnectionString);
        builder.UseSetting("Messaging:Enabled", enableMessaging ? "true" : "false");
        if (enableMessaging)
        {
            builder.UseSetting("ConnectionStrings:rabbitmq", RabbitMqConnection);
        }
    }
}
