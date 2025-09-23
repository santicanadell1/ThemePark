using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class DateTimeBusinessLogic : IDateTimeBusinessLogic
{
    private readonly IDateTimeRepository _dateTimeRepository;

    public DateTimeBusinessLogic(IDateTimeRepository dateTimeRepository)
    {
        _dateTimeRepository = dateTimeRepository;

        // Inicializar la fecha del sistema automáticamente si no existe
        var currentDateTime = _dateTimeRepository.GetCurrentDateTime();
        if (currentDateTime == null)
        {
            _dateTimeRepository.SetCurrentDateTime(DateTime.Now);
        }
    }

    public string GetCurrentDateTime()
    {
        var dateTime = _dateTimeRepository.GetCurrentDateTime()!.Value;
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

        ValidateNotInThePast(parsedDateTime);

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

    private void ValidateNotInThePast(DateTime newDateTime)
    {
        var currentSystemDateTime = _dateTimeRepository.GetCurrentDateTime();
        if (currentSystemDateTime.HasValue && newDateTime < currentSystemDateTime.Value)
        {
            throw new ArgumentException("No se puede establecer una fecha anterior a la fecha actual del sistema");
        }
    }
}
