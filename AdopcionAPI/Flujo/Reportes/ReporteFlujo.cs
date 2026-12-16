using Abstracciones.Reportes;

namespace Flujo.Reportes;

public class ReporteFlujo : IReporteFlujo
{
    private readonly IReporteDA _reporteDA;

    public ReporteFlujo(IReporteDA reporteDA) => _reporteDA = reporteDA;

    public Task<ResumenTableroDto> ObtenerResumenTableroAsync(CancellationToken ct) =>
        _reporteDA.ObtenerResumenTableroAsync(ct);
}
