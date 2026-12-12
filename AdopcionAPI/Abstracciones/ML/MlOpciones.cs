using System;
using System.Collections.Generic;
using System.Text;

namespace Abstracciones.ML
{
    public class MlOpciones
    {

        public const string Seccion = "ML";
        public double UmbralFavorable { get; set; } = 0.75;
        public double UmbralRiesgo { get; set; } = 0.50;
        public int MinFilasEntrenamiento { get; set; } = 200;
        public int MinFilasPorClase { get; set; } = 30;


    }
}
