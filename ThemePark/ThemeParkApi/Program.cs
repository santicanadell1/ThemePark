using Microsoft.EntityFrameworkCore;
using ThemePark.BusinessLogic;
using ThemePark.DataAccess;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework
builder.Services.AddDbContext<ThemeParkDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDateTimeBusinessLogic, DateTimeBusinessLogic>();

// Data Access
builder.Services.AddScoped<IDateTimeRepository, DateTimeRepository>();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
