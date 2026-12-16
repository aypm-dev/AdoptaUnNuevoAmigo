using Abstracciones.Animales;
using Abstracciones.Comunes;
using Abstracciones.Seguimientos;
using System;
using System.Collections.Generic;
using System.Text;
using static Abstracciones.Solicitudes.SolicitudAdopcionDtos;

namespace Abstracciones.Solicitudes
{
    public interface ISolicitudDA
    {

        Task<ResultadoPaginado<SolicitudAdopcion>> BuscarAsync(SolicitudFiltro filtro, CancellationToken ct);
        Task<SolicitudAdopcion?> ObtenerPorIdAsync(int id, CancellationToken ct);

        /// <summary>Inserta la solicitud, pone el animal en EnProceso y registra la bitácora inicial en un único SaveChanges.</summary>
        Task<SolicitudAdopcion> AgregarAsync(SolicitudAdopcion solicitud, BitacoraSolicitud? bitacora, CancellationToken ct);

        /// <summary>Cambia el estado de la solicitud, del animal y registra la bitácora atómicamente con concurrencia optimista.</summary>
        Task<bool> CambiarEstadoAsync(int id, EstadoSolicitud nuevo, EstadoAnimal estadoAnimal,
            DateTime? fechaResolucion, IReadOnlyList<SeguimientoPostAdopcion>? seguimientos,
            BitacoraSolicitud? bitacora, byte[]? rowVersion, CancellationToken ct);

        /// <summary>Devuelve el historial cronológico de cambios de estado de una solicitud (solo lectura).</summary>
        Task<IReadOnlyList<BitacoraSolicitud>> ListarBitacoraAsync(int solicitudId, CancellationToken ct);

        Task<bool> ExisteActivaParaAnimalAsync(int animalId, CancellationToken ct);
        Task<DateTime?> UltimoRechazoAsync(int adoptanteId, CancellationToken ct);
        Task<int> ContarAnimalesEnSeguimientoAsync(int adoptanteId, CancellationToken ct);

    }
}
