var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("mysql-password", secret: true);
var database = builder.AddMySql("mysql", password: password)
    .WithImageTag("8.4.9")
    .WithDataVolume()
    .AddDatabase("carwash");

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithDataVolume()
    .WithManagementPlugin();

var api = builder.AddProject<Projects.CarWash_Api>("api")
    .WithReference(database)
    .WithReference(rabbitmq)
    .WaitFor(database)
    .WaitFor(rabbitmq)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.CarWash_Generator>("generator")
    .WithReference(rabbitmq)
    .WithEnvironment("CarWashApiUrl", api.GetEndpoint("http"))
    .WaitFor(rabbitmq)
    .WaitFor(api);

builder.AddProject<Projects.CarWash_Web>("web")
    .WithReference(api)
    .WithEnvironment("CarWashApiUrl", api.GetEndpoint("http"))
    .WaitFor(api);

builder.Build().Run();
