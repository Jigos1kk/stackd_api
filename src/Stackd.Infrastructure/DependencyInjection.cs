using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stackd.Infrastructure.Persistence;

namespace Stackd.Infrastructure;

public static class DependencyInjection
{
    // Регистрирует AppDbContext с PostgreSQL (Npgsql).
    // Привязка PG enum status_category выполняется в AppDbContext.OnModelCreating.
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Строка подключения 'DefaultConnection' не найдена в конфигурации.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}
