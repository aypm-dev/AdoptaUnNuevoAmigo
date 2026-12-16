namespace Abstracciones.Reportes;

/// <summary>
/// Resumen operativo del refugio devuelto por el procedimiento almacenado sp_ResumenTableroRefugio.
/// </summary>
public class ResumenTableroDto
{
    public int AnimalesDisponibles { get; set; }
    public int SolicitudesActivas { get; set; }
    public int AdopcionesCompletadas { get; set; }
    public int SeguimientosPendientes { get; set; }
}
