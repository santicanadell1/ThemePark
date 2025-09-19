using Microsoft.EntityFrameworkCore;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext : DbContext
{
    public ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // aquí van las entidades mapeadas a la base de datos
        base.OnModelCreating(modelBuilder);
    }
}
