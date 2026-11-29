using Microsoft.Extensions.DependencyInjection;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.BusinessLogicLayer.Services;

namespace TiffinService.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IQrService, QrService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IManifestService, ManifestService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<IParentService, ParentService>();
        services.AddScoped<IRiderService, RiderService>();
        services.AddScoped<IHubService, HubService>();

        return services;
    }
}
