using ThemePark.BusinessLogic.Algorithms;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringAlgorithmFactory(IEventRepository eventRepository) : IScoringAlgorithmFactory
{
    public IScoringAlgorithm CreateAlgorithm(TipoEstrategia tipoEstrategia)
    {
        return tipoEstrategia switch
        {
            TipoEstrategia.PuntuacionPorAtraccion => new PuntuacionPorAtraccionAlgorithm(),
            TipoEstrategia.PuntuacionCombo => new PuntuacionComboAlgorithm(),
            TipoEstrategia.PuntuacionPorEvento => new PuntuacionPorEventoAlgorithm(eventRepository),
            _ => throw ScoringStrategyException.UnsupportedAlgorithmType(tipoEstrategia.ToString())
        };
    }
}
