namespace ThemePark.IDataAccess;

public interface IDateTimeRepository
{
    string GetCurrentDateTime();
    void SetCurrentDateTime(string dateTime);
}
