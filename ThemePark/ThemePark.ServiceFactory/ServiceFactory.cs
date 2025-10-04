using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThemePark.BusinessLogic;
using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.Exceptions;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.ServiceFactory;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddThemeParkServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure Entity Framework
        services.AddDbContext<ThemeParkDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Business Logic Services
        services.AddScoped<IAttractionsBusinessLogic, AttractionsBusinessLogic>();
        services.AddScoped<IDateTimeBusinessLogic, DateTimeBusinessLogic>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEventsService, EventService>();
        services.AddScoped<IScoringStrategyService, ScoringStrategyService>();
        services.AddScoped<IScoringAlgorithmFactory, ScoringAlgorithmFactory>();
        services.AddScoped<ITicketsBusinessLogic, TicketsBusinessLogic>();
        services.AddScoped<IScoringStrategyRepository, ScoringStrategyRepository>();
        services.AddScoped<IRankingService, RankingService>();

        // Data Access Repositories
        services.AddScoped<IAttractionRepository, AttractionRepository>();
        services.AddScoped<IDateTimeRepository, DateTimeRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IVisitRepository, VisitRepository>();
        services.AddScoped<IIncidentRepository, IncidentRepository>();
        services.AddScoped<ITicketsRepository, TicketsRepository>();
        services.AddScoped<IEventRepository, EventRepository>();

        return services;
    }

    public static IMvcBuilder ConfigureModelValidation(this IMvcBuilder mvcBuilder)
    {
        return mvcBuilder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray()
                    );

                return new ObjectResult(new
                {
                    title = "Error de Validación",
                    status = 400,
                    message = "El request contiene errores de validación",
                    errors = errors
                })
                {
                    StatusCode = 400
                };
            };
        });
    }
}
