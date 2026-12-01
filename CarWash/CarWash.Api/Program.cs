using CarWash.Api;
using CarWash.Application;
using CarWash.Application.Services;
using CarWash.Contracts.Analytics;
using CarWash.Contracts.Crud;
using CarWash.Contracts.Dto;
using CarWash.Domain;
using CarWash.Infrastructure.InMemory;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var seed = new CarWashSeed();
builder.Services.AddSingleton<IRepository<Client>>(new InMemoryRepository<Client>(seed.Clients));
builder.Services.AddSingleton<IRepository<Vehicle>>(new InMemoryRepository<Vehicle>(seed.Vehicles));
builder.Services.AddSingleton<IRepository<Service>>(new InMemoryRepository<Service>(seed.Services));
builder.Services.AddSingleton<IRepository<Order>>(new InMemoryRepository<Order>(seed.Orders));
builder.Services.AddSingleton<CarWashGate>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICrudService<ServiceDto, ServiceEditDto>, ServiceCatalog>();
builder.Services.AddScoped<ICrudService<ClientDto, ClientEditDto>, ClientService>();
builder.Services.AddScoped<ICrudService<VehicleDto, VehicleEditDto>, VehicleService>();
builder.Services.AddScoped<ICrudService<OrderDto, OrderEditDto>, OrderService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
