using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IScoringAlgorithmFactory
{
    IScoringAlgorithm CreateAlgorithm(TipoEstrategia tipoEstrategia);
}