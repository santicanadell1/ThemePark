using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class DateTimeBusinessLogic : IDateTimeBusinessLogic
{
    private readonly IDateTimeRepository _dateTimeRepository;

    public DateTimeBusinessLogic(IDateTimeRepository dateTimeRepository)
    {
        _dateTimeRepository = dateTimeRepository;
    }

    public string GetCurrentDateTime()
    {
        return _dateTimeRepository.GetCurrentDateTime();
    }

    public string SetCurrentDateTime(object request)
    {
        throw new NotImplementedException();
    }
}