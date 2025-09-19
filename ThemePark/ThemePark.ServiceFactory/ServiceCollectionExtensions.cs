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

        // Data Access
        services.AddScoped<IDateTimeRepository, DateTimeRepository>();

        return services;
    }
}
