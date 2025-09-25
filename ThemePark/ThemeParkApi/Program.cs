using Microsoft.EntityFrameworkCore;
using ThemePark.BusinessLogic;
using ThemePark.DataAccess;
using ThemePark.DataAccess.Repositories;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework
builder.Services.AddDbContext<ThemeParkDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDateTimeBusinessLogic, DateTimeBusinessLogic>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITicketsBusinessLogic, TicketsBusinessLogic>();
builder.Services.AddScoped<IScoringStrategyRepository, ScoringStrategyRepository>();

// TODO: Add IScoringStrategyService and IScoringAlgorithmFactory when IEventRepository is implemented

// Data Access
builder.Services.AddScoped<IDateTimeRepository, DateTimeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();

// builder.Services.AddScoped<ITicketsRepository, TicketsRepository>(); // TODO: Implement TicketsRepository
builder.Services.AddScoped<IScoringStrategyRepository, ScoringStrategyRepository>();

// TODO: Add IEventRepository when EventRepository is implemented

var app = builder.Build();

// Inicializar sistema de fecha automáticamente al arrancar
using(var scope = app.Services.CreateScope())
{
    var dateTimeService = scope.ServiceProvider.GetRequiredService<IDateTimeBusinessLogic>();

    // El constructor se ejecuta aquí, inicializando la fecha si es necesario
}

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
