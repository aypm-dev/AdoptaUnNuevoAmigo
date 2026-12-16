namespace Abstracciones.Reportes;

public interface IReporteDA
{
    Task<ResumenTableroDto> ObtenerResumenTableroAsync(CancellationToken ct);
}
