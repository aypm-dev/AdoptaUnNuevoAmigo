namespace Abstracciones.Animales
{
    public enum EstadoAnimal { Disponible, EnProceso, EnSeguimiento, Adoptado, NoAdoptable }
}

namespace Abstracciones.Seguimientos
{
    public enum HitoSeguimiento { Dias30 = 30, Dias60 = 60, Dias90 = 90 }
    public enum EstadoSeguimiento { Pendiente, Favorable, Desfavorable, Vencido, Omitido }
}

namespace Abstracciones.Solicitudes
{
    public enum EstadoSolicitud { Enviada, EnRevision, VisitaProgramada, Aprobada, Rechazada, Cancelada }
}

namespace Abstracciones.VisitasDomiciliarias
{
    public enum ResultadoVisita { Pendiente, Favorable, Desfavorable }
}
