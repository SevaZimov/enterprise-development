using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CarWash.Infrastructure.MySql;

/// <summary>Создаёт контекст для команд dotnet ef.</summary>
public sealed class CarWashDbContextFactory : IDesignTimeDbContextFactory<CarWashDbContext>
{
    public CarWashDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__carwash");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Задай ConnectionStrings__carwash для команд dotnet ef.");
        }

        var options = new DbContextOptionsBuilder<CarWashDbContext>().UseMySQL(connectionString);
        return new(options.Options);
    }
}
