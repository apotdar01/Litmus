using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TiffinService.DataEntities.Context;
using TiffinService.RepositoryLayer.Interfaces;
using TiffinService.RepositoryLayer.Repositories;

namespace TiffinService.RepositoryLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositoryLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var azureSqlConn = configuration.GetConnectionString("AzureSql");
        var defaultConn = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=tiffin_service.db";

        services.AddDbContext<TiffinDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(azureSqlConn))
            {
                options.UseSqlServer(azureSqlConn, sql =>
                    sql.MigrationsHistoryTable("__EFMigrationsHistory", "tiffin"));
            }
            else
            {
                options.UseSqlite(defaultConn);
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMasterRepository, MasterRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IRiderRepository, RiderRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<IAuditNotificationRepository, AuditNotificationRepository>();

        return services;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TiffinDbContext>();
        await DbInitializer.SeedAsync(db);
    }
}
