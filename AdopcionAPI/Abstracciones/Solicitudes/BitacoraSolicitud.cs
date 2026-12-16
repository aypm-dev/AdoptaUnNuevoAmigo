using System;

namespace Abstracciones.Solicitudes;

/// <summary>
/// Registro inmutable de trazabilidad (bitácora) para cada creación y cambio de estado de una SolicitudAdopcion.
/// No se permite editar ni eliminar desde el sistema.
/// </summary>
public class BitacoraSolicitud
{
    public int Id { get; set; }
    public int SolicitudId { get; set; }
    public EstadoSolicitud? EstadoAnterior { get; set; }
    public EstadoSolicitud EstadoNuevo { get; set; }
    public string UsuarioCorreo { get; set; } = "sistema";
    public string? Comentario { get; set; }
    public DateTime FechaUtc { get; set; }

    public SolicitudAdopcion Solicitud { get; set; } = null!;
}
