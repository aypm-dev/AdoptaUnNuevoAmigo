using System;
using System.Collections.Generic;
using System.Text;
using static Abstracciones.ML.MlDtos;

namespace Abstracciones.ML
{
    public interface IPrediccionFlujo
    {

        Task<PrediccionDto> PredecirParAsync(int animalId, int adoptanteId, CancellationToken ct);
        Task<PrediccionDto> PredecirSolicitudAsync(int solicitudId, CancellationToken ct);
        ModeloInfo ObtenerModeloInfo();
        Task<ModeloInfo> EntrenarAsync(EntrenarDTO dto, CancellationToken ct);

    }
}
