namespace Abstracciones.Reportes;

public interface IReporteFlujo
{
    Task<ResumenTableroDto> ObtenerResumenTableroAsync(CancellationToken ct);
}
