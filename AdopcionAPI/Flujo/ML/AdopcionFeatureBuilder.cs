using Abstracciones.Adoptantes;
using Abstracciones.Animales;
using Abstracciones.ML;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Flujo.ML
{
    public static class AdopcionFeatureBuilder
    {

        public static AdopcionFeatures Construir(DateTime fechaRef, DateTime fechaNacimiento, string tamanio,
            string esterilizado, int tipoViviendaId, bool experienciaPreviaMascotas, bool hayNinosEnCasa, int cantidadOtrasMascotas, int horasFueraDeCasa) => new()
            {
                EdadAnimalMeses = (float)Math.Max(0, (fechaRef - fechaNacimiento).TotalDays / 30.4375),
                Tamanio = Normalizar(tamanio),
                Esterilizado = Normalizar(esterilizado),
                TipoVivienda = tipoViviendaId.ToString(),
                ExperienciaPrevia = experienciaPreviaMascotas ? 1 : 0,
                HayNinos = hayNinosEnCasa ? 1 : 0,
                CantidadOtrasMascotas = cantidadOtrasMascotas,
                HorasFueraDeCasa = horasFueraDeCasa
            };

        public static AdopcionFeatures Construir(Animal a, Adoptante d, DateTime fechaRef) =>
           Construir(fechaRef, a.FechaNacimiento, a.Tamanio, a.Esterilizado, d.TipoViviendaId,
               d.ExperienciaPreviaMascotas, d.HayNinosEnCasa, d.CantidadOtrasMascotas, d.HorasFueraDeCasa);

        public static AdopcionDato Construir(DatoHistorico h) => AdopcionDato.Desde(
            Construir(h.FechaSolicitud, h.FechaNacimiento, h.Tamanio, h.Esterilizado, h.TipoViviendaId,
                h.ExperienciaPrevia, h.HayNinos, h.CantidadOtrasMascotas, h.HorasFueraDeCasa), h.Exito);

        public static string Normalizar(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "desconocido";
            var sb = new StringBuilder();
            foreach (var c in s.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString();
        }

    }
}
