using Abstracciones.ML;
using Abstracciones.Seguimientos;
using DA.Contexto.AdopcionContexto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA.ML
{
    public class PrediccionDA : IPrediccionDA
    {

        private readonly AdopcionContexto _ctx;

        public PrediccionDA(AdopcionContexto ctx)
        {
            _ctx = ctx;
        }

        public async Task<IReadOnlyList<DatoHistorico>> ObtenerHistoricoAsync(CancellationToken ct) =>
            await(from e in _ctx.Eventos.AsNoTracking()
                  join s in _ctx.Solicitudes on e.SolicitudId equals s.IdSolicitud
                  join a in _ctx.Animales on s.AnimalId equals a.IdAnimal
                  join d in _ctx.Adoptantes on s.AdoptanteId equals d.IdAdoptante
                  select new DatoHistorico(s.FechaSolicitud, a.FechaNacimiento, a.Tamanio, a.Esterilizado,
                      d.TipoViviendaId, d.ExperienciaPreviaMascotas, d.HayNinosEnCasa, d.CantidadOtrasMascotas,
                      d.HorasFueraDeCasa, e.Tipo == TipoEventoAdopcion.AdopcionDefinitiva))
                  .ToListAsync(ct);




        public async Task<IReadOnlyList<int>> ObtenerTiposViviendaAsync(CancellationToken ct) =>
            await _ctx.TiposViviendas.AsNoTracking().Select(t => t.IdTipoVivienda).ToListAsync(ct);

    }
}
