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

    public string SetCurrentDateTime(string fechaHora)
    {
        if(string.IsNullOrEmpty(fechaHora))
        {
            throw new ArgumentException("fechaHora cannot be null or empty");
        }

        ValidateDateTimeFormat(fechaHora);

        var parsedDateTime = DateTime.ParseExact(fechaHora, ["yyyy-MM-ddTHH:mm", "yyyy-M-dd HH:mm"], null, System.Globalization.DateTimeStyles.None);
        _dateTimeRepository.SetCurrentDateTime(parsedDateTime);
        return fechaHora;
    }

    private static void ValidateDateTimeFormat(string dateTimeValue)
    {
        string[] validFormats = ["yyyy-MM-ddTHH:mm", "yyyy-M-dd HH:mm"];

        if(!DateTime.TryParseExact(dateTimeValue, validFormats, null, System.Globalization.DateTimeStyles.None, out _))
        {
            throw new FormatException("Invalid datetime format. Expected format: yyyy-MM-ddTHH:mm or yyyy-M-dd HH:mm");
        }
    }
}
