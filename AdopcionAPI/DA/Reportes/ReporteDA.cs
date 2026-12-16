using Abstracciones.Reportes;
using DA.Contexto.AdopcionContexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Reportes;

public class ReporteDA : IReporteDA
{
    private readonly AdopcionContexto _ctx;

    public ReporteDA(AdopcionContexto ctx) => _ctx = ctx;

    public async Task<ResumenTableroDto> ObtenerResumenTableroAsync(CancellationToken ct)
    {
        var filas = await _ctx.Database
            .SqlQueryRaw<ResumenTableroDto>("EXEC dbo.sp_ResumenTableroRefugio")
            .ToListAsync(ct);

        return filas.FirstOrDefault() ?? new ResumenTableroDto();
    }
}
