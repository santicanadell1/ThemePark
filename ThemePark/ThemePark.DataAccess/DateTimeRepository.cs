using Microsoft.EntityFrameworkCore;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess;

public class DateTimeRepository : IDateTimeRepository
{
    private readonly DbContext _context;
    private DateTime? _customDateTime;

    public DateTimeRepository(DbContext context)
    {
        _context = context;
    }

    public DateTime? GetCurrentDateTime()
    {
        return _customDateTime;
    }

    public void SetCurrentDateTime(DateTime? dateTime)
    {
        _customDateTime = dateTime;
    }
}
