using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThemePark.DataAccess;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;
using ThemePark.ServiceFactory;

namespace ThemePark.TestServiceFactory;

[TestClass]
public class ServiceFactoryTests
{
    private IServiceCollection _services = null!;
    private IConfiguration _configuration = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _services = new ServiceCollection();

        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(new Dictionary<string, string>
        {
            { "ConnectionStrings:DefaultConnection", "Server=localhost;Database=TestDb;User Id=sa;Password=Test123;" }
        }

        !);
        _configuration = configurationBuilder.Build();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _services = null!;
        _configuration = null!;
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldRegisterDbContext()
    {
        _services.AddThemeParkServices(_configuration);

        var serviceDescriptor = _services.FirstOrDefault(s => s.ServiceType == typeof(ThemeParkDbContext));

        Assert.IsNotNull(serviceDescriptor);
        Assert.AreEqual(ServiceLifetime.Scoped, serviceDescriptor.Lifetime);
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldRegisterAllBusinessLogicServices()
    {
        _services.AddThemeParkServices(_configuration);

        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IAttractionsBusinessLogic)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IDateTimeBusinessLogic)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IUserService)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IAuthService)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IEventsService)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IScoringStrategyService)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IScoringAlgorithmFactory)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(ITicketsBusinessLogic)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IRankingService)));
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldRegisterAllRepositories()
    {
        _services.AddThemeParkServices(_configuration);

        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IAttractionRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IDateTimeRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IUserRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(ISessionRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IUserRankingRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IVisitRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IIncidentRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(ITicketsRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IEventRepository)));
        Assert.IsNotNull(_services.FirstOrDefault(s => s.ServiceType == typeof(IScoringStrategyRepository)));
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldReturnServiceCollection()
    {
        var result = _services.AddThemeParkServices(_configuration);

        Assert.IsNotNull(result);
        Assert.AreSame(_services, result);
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldRegisterServicesAsScoped()
    {
        _services.AddThemeParkServices(_configuration);

        var attractionsService = _services.FirstOrDefault(s => s.ServiceType == typeof(IAttractionsBusinessLogic));
        var userService = _services.FirstOrDefault(s => s.ServiceType == typeof(IUserService));
        var authService = _services.FirstOrDefault(s => s.ServiceType == typeof(IAuthService));

        Assert.IsNotNull(attractionsService);
        Assert.AreEqual(ServiceLifetime.Scoped, attractionsService.Lifetime);

        Assert.IsNotNull(userService);
        Assert.AreEqual(ServiceLifetime.Scoped, userService.Lifetime);

        Assert.IsNotNull(authService);
        Assert.AreEqual(ServiceLifetime.Scoped, authService.Lifetime);
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldRegisterAllServicesWithCorrectLifetime()
    {
        _services.AddThemeParkServices(_configuration);

        var allServices = _services.Where(s =>
            s.ServiceType.Namespace != null &&
            (s.ServiceType.Namespace.StartsWith("ThemePark.IBusinessLogic") ||
             s.ServiceType.Namespace.StartsWith("ThemePark.IDataAccess")));

        foreach (var service in allServices)
        {
            Assert.AreEqual(ServiceLifetime.Scoped, service.Lifetime,
                $"Service {service.ServiceType.Name} should be registered as Scoped");
        }
    }

    [TestMethod]
    public void AddThemeParkServices_ShouldConfigureDbContext()
    {
        _services.AddThemeParkServices(_configuration);

        var dbContextDescriptor = _services.FirstOrDefault(s => s.ServiceType == typeof(ThemeParkDbContext));

        Assert.IsNotNull(dbContextDescriptor);
        Assert.AreEqual(ServiceLifetime.Scoped, dbContextDescriptor.Lifetime);
    }
}
