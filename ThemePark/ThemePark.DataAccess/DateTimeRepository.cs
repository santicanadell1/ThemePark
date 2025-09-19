using ThemePark.Domain.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess;

public class DateTimeRepository(ThemeParkDbContext context) : IDateTimeRepository
{
    private readonly ThemeParkDbContext _context = context;

    public DateTime? GetCurrentDateTime()
    {
        var systemDateTime = _context.SystemDateTimes.FirstOrDefault();

        if(systemDateTime == null)
        {
            // Si no hay registro, crear uno con la fecha actual del sistema
            var currentSystemTime = DateTime.Now;
            systemDateTime = new SystemDateTime { CurrentDateTime = currentSystemTime };
            _context.SystemDateTimes.Add(systemDateTime);
            _context.SaveChanges();
            return currentSystemTime;
        }

        return systemDateTime.CurrentDateTime;
    }

    public void SetCurrentDateTime(DateTime? dateTime)
    {
        var systemDateTime = _context.SystemDateTimes.FirstOrDefault();

        if(systemDateTime == null)
        {
            systemDateTime = new SystemDateTime { CurrentDateTime = dateTime };
            _context.SystemDateTimes.Add(systemDateTime);
        }
        else
        {
            systemDateTime.CurrentDateTime = dateTime;
        }

        _context.SaveChanges();
    }
}
