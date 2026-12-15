using Abstracciones.ML;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flujo.ML
{
    public class GeneradorDatasetSintetico
    {

        public static IReadOnlyList<AdopcionDato> Generar(int filas, double tasaDevolucion, IReadOnlyList<int> tiposVivienda, int semilla)
        {

            var rng = new Random(semilla);
            var tipos = tiposVivienda.OrderBy(x => x).ToArray();
            var tamanios = new[] { "pequeno", "mediano", "grande" };
            var datos = new List<AdopcionDato>(filas);
            var riesgo = new double[filas];

            for (int i = 0; i < filas; i++)
            {
                var idx = rng.Next(tipos.Length);
                var d = new AdopcionDato
                {
                    EdadAnimalMeses = (float)Math.Round(Math.Min(180, 2 - Math.Log(1 - rng.NextDouble()) * 30), 1),
                    Tamanio = tamanios[rng.Next(tamanios.Length)],
                    Esterilizado = rng.NextDouble() < 0.6 ? "si" : "no",
                    TipoVivienda = tipos[idx].ToString(),
                    ExperienciaPrevia = rng.NextDouble() < 0.55 ? 1 : 0,
                    HayNinos = rng.NextDouble() < 0.40 ? 1 : 0,
                    CantidadOtrasMascotas = (float)Math.Min(4, (int)(-Math.Log(1 - rng.NextDouble()) * 1.2)),
                    HorasFueraDeCasa = rng.Next(1, 13)
                };

                double espacioReducido = tipos.Length == 1 ? 0 : 1 - (double)idx / (tipos.Length - 1);   // 1 = la más pequeña
                double r = 0.18 * (d.HorasFueraDeCasa - 6);
                r -= 0.9 * d.ExperienciaPrevia;
                if (d.Tamanio == "grande") r += 1.4 * espacioReducido;
                else if (d.Tamanio == "mediano") r += 0.5 * espacioReducido;
                if (d.EdadAnimalMeses < 12 && d.HorasFueraDeCasa > 8) r += 0.9;
                if (d.Esterilizado == "no") r += 0.4;
                r += 0.25 * Math.Max(0, d.CantidadOtrasMascotas - 2);
                r += 0.5 * Normal(rng);   // ruido: evita un AUC de 0.99 que no se sostiene

                datos.Add(d);
                riesgo[i] = r;

            }

            double lo = -15, hi = 15;
            for (int k = 0; k < 60; k++)
            {
                var mid = (lo + hi) / 2;
                if (riesgo.Average(r => Sigmoide(r + mid)) < tasaDevolucion) lo = mid; else hi = mid;
            }
            var b = (lo + hi) / 2;

            for (int i = 0; i < filas; i++)
                datos[i].Exito = rng.NextDouble() >= Sigmoide(riesgo[i] + b);   // Exito = no devuelta

            return datos;

        }

        private static double Sigmoide(double x) => 1.0 / (1.0 + Math.Exp(-x));
        private static double Normal(Random rng) =>
            Math.Sqrt(-2.0 * Math.Log(1.0 - rng.NextDouble())) * Math.Cos(2.0 * Math.PI * rng.NextDouble());

    }
}
