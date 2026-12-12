using System;
using System.Collections.Generic;
using System.Text;

namespace Abstracciones.ML
{

    public enum OrigenDatos { Sintetico, Real}
    public enum NivelPrediccion { Favorable, Intermedio, AltoRiesgo }

    public class AdopcionFeatures
    {

        public float EdadAnimalMeses { get; set; }
        public string Tamanio { get; set; }

        public string Esterilizado { get; set; }
        public string TipoVivienda { get; set; }
        public float ExperienciaPrevia { get; set; }                // 0/1
        public float HayNinos { get; set; }                         // 0/1
        public float CantidadOtrasMascotas { get; set; }
        public float HorasFueraDeCasa { get; set; }
    }
}
