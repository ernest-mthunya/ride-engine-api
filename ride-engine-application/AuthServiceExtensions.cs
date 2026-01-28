using Microsoft.Extensions.DependencyInjection;
using ride_engine_application.interfaces;
using ride_engine_application.services;

namespace ride_engine_application;
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IAuthService, AuthService>();

        return services;
    }
}
   
