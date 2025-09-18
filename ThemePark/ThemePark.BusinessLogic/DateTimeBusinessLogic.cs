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

        ValidateDateTimeFormat(fechaHoraValue);

        _dateTimeRepository.SetCurrentDateTime(fechaHoraValue);
        return fechaHoraValue;
    }

    private static void ValidateDateTimeFormat(string dateTimeValue)
    {
        string[] validFormats = { "yyyy-MM-ddTHH:mm", "yyyy-M-dd hh:mm" };

        if (!DateTime.TryParseExact(dateTimeValue, validFormats, null, System.Globalization.DateTimeStyles.None, out _))
        {
            throw new FormatException("Invalid datetime format. Expected format: yyyy-MM-ddTHH:mm or yyyy-M-dd hh:mm");
        }
    }
}
