using Microsoft.Extensions.DependencyInjection;
using ThemePark.BusinessLogic;
using ThemePark.DataAccess;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.ServiceFactory;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddThemeParkServices(this IServiceCollection services)
    {
        // Business Logic
        services.AddScoped<IDateTimeBusinessLogic, DateTimeBusinessLogic>();

        // Data Access - Singleton para mantener estado global de DateTime
        services.AddSingleton<IDateTimeRepository>(provider =>
        {
            using var scope = provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ThemeParkDbContext>();
            return new DateTimeRepository(context);
        });

        return services;
    }
}