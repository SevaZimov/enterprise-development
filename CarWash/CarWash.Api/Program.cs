using CarWash.Api;
using CarWash.Api.Messaging;
using CarWash.Application;
using CarWash.Application.Services;
using CarWash.Contracts.Analytics;
using CarWash.Contracts.Crud;
using CarWash.Contracts.Dto;
using CarWash.Domain;
using CarWash.Infrastructure.MySql;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddHostedService<OrderConsumer>();

builder.Services.AddDbContext<CarWashDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("carwash")
        ?? throw new InvalidOperationException("Строка подключения к MySQL не задана. Запусти CarWash.AppHost.");
    options.UseMySQL(connectionString);
});
builder.Services.AddScoped(typeof(IRepository<>), typeof(MySqlRepository<>));
builder.Services.AddSingleton<CarWashGate>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICrudService<ServiceDto, ServiceEditDto>, ServiceCatalog>();
builder.Services.AddScoped<ICrudService<ClientDto, ClientEditDto>, ClientService>();
builder.Services.AddScoped<ICrudService<VehicleDto, VehicleEditDto>, VehicleService>();
builder.Services.AddScoped<ICrudService<OrderDto, OrderEditDto>, OrderService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IAnalyticsRepository, MySqlAnalyticsRepository>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<CarWashDbContext>();
    await database.Database.MigrateAsync();
}

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
