using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class DateTimeBusinessLogic(IDateTimeRepository dateTimeRepository) : IDateTimeBusinessLogic
{
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;

    public string GetCurrentDateTime()
    {
        var dateTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        return dateTime.ToString("yyyy-MM-ddTHH:mm");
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

        var parsedDateTime = DateTime.ParseExact(fechaHoraValue, ["yyyy-MM-ddTHH:mm", "yyyy-M-dd hh:mm"], null, System.Globalization.DateTimeStyles.None);
        _dateTimeRepository.SetCurrentDateTime(parsedDateTime);
        return fechaHoraValue;
    }

    private static void ValidateDateTimeFormat(string dateTimeValue)
    {
        string[] validFormats = ["yyyy-MM-ddTHH:mm", "yyyy-M-dd hh:mm"];

        if(!DateTime.TryParseExact(dateTimeValue, validFormats, null, System.Globalization.DateTimeStyles.None, out _))
        {
            throw new FormatException("Invalid datetime format. Expected format: yyyy-MM-ddTHH:mm or yyyy-M-dd hh:mm");
        }
    }
}
