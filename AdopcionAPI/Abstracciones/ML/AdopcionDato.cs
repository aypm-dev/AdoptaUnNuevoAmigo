using System;
using System.Collections.Generic;
using System.Text;

namespace Abstracciones.ML
{
    public class AdopcionDato : AdopcionFeatures
    {

        public bool Exito { get; set; }

         public static AdopcionDato Desde(AdopcionFeatures f, bool exito = false) => new()
        {
            EdadAnimalMeses = f.EdadAnimalMeses, Tamanio = f.Tamanio, Esterilizado = f.Esterilizado,
            TipoVivienda = f.TipoVivienda, ExperienciaPrevia = f.ExperienciaPrevia, HayNinos = f.HayNinos,
            CantidadOtrasMascotas = f.CantidadOtrasMascotas, HorasFueraDeCasa = f.HorasFueraDeCasa, Exito = exito
        };

    }

    /// <summary>Fila cruda de la BD: adopción cerrada con su desenlace.</summary>
    public record DatoHistorico(DateTime FechaSolicitud, DateTime FechaNacimiento, string Tamanio, string Esterilizado,
        int TipoViviendaId, bool ExperienciaPrevia, bool HayNinos, int CantidadOtrasMascotas, int HorasFueraDeCasa, bool Exito);

    public record MatrizConfusion(int ExitoPredichoExito, int ExitoPredichoDevuelta, int DevueltaPredichaExito, int DevueltaPredichaDevuelta);

    public record MetricasModelo(double Auc, double Accuracy, double AccuracyBase, double PrecisionExito, double RecallExito,
        double F1Exito, double PrecisionDevuelta, double RecallDevuelta, MatrizConfusion Matriz);

    public record ImportanciaVariable(string Variable, double CaidaAuc);

    public record ModeloInfo(string Version, DateTime EntrenadoEnUtc, string Origen, string Algoritmo,
        int FilasEntrenamiento, int FilasPrueba, double TasaExito, MetricasModelo Metricas,
        IReadOnlyList<ImportanciaVariable> Importancias);

}
