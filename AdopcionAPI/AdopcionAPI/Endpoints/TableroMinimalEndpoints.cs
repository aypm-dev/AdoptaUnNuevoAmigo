using Abstracciones.Reportes;

namespace AdopcionAPI.Endpoints;

/// <summary>
/// Endpoints Minimal API complementarios al endpoint /salud.
/// Delegan toda la lógica a Flujo y utilizan la restricción de ruta personalizada {cedula:cedulaCR}.
/// </summary>
public static class TableroMinimalEndpoints
{
    public static IEndpointRouteBuilder MapTableroMinimal(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/minimal").WithTags("Minimal API");

        grupo.MapGet("/tablero-resumen", async (IReporteFlujo reporteFlujo, CancellationToken ct) =>
                Results.Ok(await reporteFlujo.ObtenerResumenTableroAsync(ct)))
            .WithSummary("Resumen del tablero del refugio mediante procedimiento almacenado.")
            .Produces<ResumenTableroDto>(StatusCodes.Status200OK)
            .AllowAnonymous();

        grupo.MapGet("/validar-cedula/{cedula:cedulaCR}", (string cedula) =>
                Results.Ok(new
                {
                    cedula,
                    valida = true,
                    mensaje = "Formato de identificación válido (sin guiones ni espacios)."
                }))
            .WithSummary("Valida una cédula sin guiones usando la restricción de ruta personalizada cedulaCR.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .AllowAnonymous();

        return app;
    }
}
