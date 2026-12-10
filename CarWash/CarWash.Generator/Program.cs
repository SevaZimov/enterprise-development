using CarWash.Generator;
using RabbitMQ.Client;

var builder = Host.CreateApplicationBuilder(args);

var apiUrl = builder.Configuration["CarWashApiUrl"];
if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var apiAddress) || apiAddress is not { Scheme: "http" or "https" })
{
    throw new InvalidOperationException("Укажи адрес API в CarWashApiUrl или запусти CarWash.AppHost.");
}

var broker = builder.Configuration.GetConnectionString("rabbitmq");
if (string.IsNullOrWhiteSpace(broker))
{
    throw new InvalidOperationException("Строка подключения к RabbitMQ не задана. Запусти CarWash.AppHost.");
}

builder.Services.AddSingleton<HttpClient>(_ => new() { BaseAddress = apiAddress, Timeout = TimeSpan.FromSeconds(10) });
builder.Services.AddSingleton(new ConnectionFactory { Uri = new(broker), AutomaticRecoveryEnabled = false });
builder.Services.AddSingleton<OrderGenerator>();
builder.Services.AddSingleton<OrderPublisher>();
builder.Services.AddHostedService<GeneratorWorker>();

await builder.Build().RunAsync();
