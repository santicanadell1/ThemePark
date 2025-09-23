using System;

namespace ThemePark.IBusinessLogic;

public interface IEventsBusinessLogic
{
    object CreateEvent(string nombre, System.DateTime fecha, System.TimeSpan hora, int aforo, decimal costoAdicional, List<string> atraccionesIncluidas);
    void DeleteEvent(string id);
    List<object> GetAllEvents();
    object GetEventById(string id);
}