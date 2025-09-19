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
        base.OnModelCreating(modelBuilder);
    }
}