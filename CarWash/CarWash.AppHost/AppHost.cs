var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("mysql-password", secret: true);
var database = builder.AddMySql("mysql", password: password)
    .WithImageTag("8.4.9")
    .WithDataVolume()
    .AddDatabase("carwash");

builder.AddProject<Projects.CarWash_Api>("api")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
