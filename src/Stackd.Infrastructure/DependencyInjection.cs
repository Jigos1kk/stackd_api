using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stackd.Application.Common;
using Stackd.Application.Interfaces;
using Stackd.Infrastructure.Persistence;
using Stackd.Infrastructure.Services;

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

        // Open-generic CRUD: любая сущность : BaseEntity получает сервис автоматически.
        services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
        services.AddScoped<IGuidResolver, GuidResolver>();

        // Связующие таблицы вне BaseEntity — регистрируются явно.
        services.AddScoped<IWorkspaceUserService, WorkspaceUserService>();
        services.AddScoped<IWorkspaceGroupService, WorkspaceGroupService>();
        services.AddScoped<IWorkspaceGroupUserService, WorkspaceGroupUserService>();

        return services;
    }
}
