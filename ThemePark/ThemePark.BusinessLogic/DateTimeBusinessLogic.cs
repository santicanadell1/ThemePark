using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class DateTimeBusinessLogic(IDateTimeRepository dateTimeRepository) : IDateTimeBusinessLogic
{
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;

    public string GetCurrentDateTime()
    {
        return _dateTimeRepository.GetCurrentDateTime();
    }

    public string SetCurrentDateTime(object request)
    {
        var requestType = request.GetType();
        var fechaHoraProperty = requestType.GetProperty("fechaHora");

        if(fechaHoraProperty == null)
        {
            throw new ArgumentException("Request must contain fechaHora property");
        }

        var fechaHoraValue = fechaHoraProperty.GetValue(request)?.ToString();

        if(string.IsNullOrEmpty(fechaHoraValue))
        {
            throw new ArgumentException("fechaHora cannot be null or empty");
        }

        _dateTimeRepository.SetCurrentDateTime(fechaHoraValue);
        return fechaHoraValue;
    }
}
