using ThemePark.Exceptions;

namespace ThemePark.IBusinessLogic.Exceptions;

public sealed class CannotDeleteAttractionWithScheduledMaintenancesException(string attractionName) : BaseCustomException($"No se puede eliminar la atracción '{attractionName}' porque tiene mantenimientos programados. Debe eliminar los mantenimientos antes de eliminar la atracción.",
       $"Cannot delete attraction '{attractionName}' because it has scheduled maintenances. You must delete the maintenances before deleting the attraction.")
{
}
