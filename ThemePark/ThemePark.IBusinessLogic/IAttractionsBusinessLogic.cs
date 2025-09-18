namespace ThemePark.IBusinessLogic;

public interface IAttractionsBusinessLogic
{
    object CreateAttraction(object request);
    void DeleteAttraction(string nombre);
}