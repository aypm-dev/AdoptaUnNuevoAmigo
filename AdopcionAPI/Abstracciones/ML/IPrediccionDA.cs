using System;
using System.Collections.Generic;
using System.Text;

namespace Abstracciones.ML
{
    public interface IPrediccionDA
    {

        Task<IReadOnlyList<DatoHistorico>> ObtenerHistoricoAsync(CancellationToken ct);
        Task<IReadOnlyList<int>> ObtenerTiposViviendaAsync(CancellationToken ct);

    }
}
