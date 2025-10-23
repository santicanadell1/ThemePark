using ThemePark.BusinessLogic.Algorithms;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic.ScoringStrategy;

public class ScoringAlgorithmFactory(IEventRepository eventRepository, IAttractionRepository attractionRepository) : IScoringAlgorithmFactory
{
    private readonly IEventRepository _eventRepository = eventRepository;
    private readonly IAttractionRepository _attractionRepository = attractionRepository;

    public IScoringAlgorithm CreateAlgorithm(TipoEstrategia? tipoEstrategia)
    {
        return tipoEstrategia switch
        {
            TipoEstrategia.PuntuacionPorAtraccion => new PuntuacionPorAtraccionAlgorithm(_attractionRepository),
            TipoEstrategia.PuntuacionCombo => new PuntuacionComboAlgorithm(),
            TipoEstrategia.PuntuacionPorEvento => new PuntuacionPorEventoAlgorithm(_eventRepository),
            _ => throw ScoringStrategyException.UnsupportedAlgorithmType(tipoEstrategia.ToString())
        };
    }
}
