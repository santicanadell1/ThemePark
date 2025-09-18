using Microsoft.EntityFrameworkCore;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess;

public class DateTimeRepository : IDateTimeRepository
{
    private readonly DbContext _context;

    public DateTimeRepository(DbContext context)
    {
        _context = context;
    }

    public DateTime? GetCurrentDateTime()
    {
        return null;
    }

    public void SetCurrentDateTime(DateTime? dateTime)
    {
        throw new NotImplementedException();
    }
}
