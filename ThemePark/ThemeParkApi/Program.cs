using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;
using ThemePark.ServiceFactory;
using ThemeParkApi.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ExceptionFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    })
    .ConfigureModelValidation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure all ThemePark services
builder.Services.AddThemeParkServices(builder.Configuration);

var app = builder.Build();

// Inicializar sistema de fecha automáticamente al arrancar
using(var scope = app.Services.CreateScope())
{
    var dateTimeService = scope.ServiceProvider.GetRequiredService<IDateTimeBusinessLogic>();

    // El constructor se ejecuta aquí, inicializando la fecha si es necesario
}

// Cargar plugins de estrategias de puntuación con hot reload automático
var pluginLoader = app.Services.GetRequiredService<IPluginLoader>();
if(pluginLoader is ThemePark.BusinessLogic.ScoringStrategy.ScoringStrategyPluginLoader loader)
{
    // Inyectar el repository al loader para desactivación automática
    var repository = app.Services.GetRequiredService<IScoringStrategyRepository>();
    loader.SetRepository(repository);

    var pluginsPath = Path.Combine(Directory.GetCurrentDirectory(), "Plugins");
    loader.StartWatching(pluginsPath);
    Console.WriteLine($"Sistema de hot reload de plugins iniciado. Monitoreando: {pluginsPath}");
}

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
