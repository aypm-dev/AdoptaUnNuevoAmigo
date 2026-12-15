using Abstracciones.Adoptantes;
using Abstracciones.Animales;
using Abstracciones.Excepciones;
using Abstracciones.ML;
using Abstracciones.Solicitudes;
using DA.Solicitudes;
using System;
using System.Collections.Generic;
using System.Text;
using static Abstracciones.ML.MlDtos;

namespace Flujo.ML
{
    public class PrediccionFlujo : IPrediccionFlujo
    {

        private readonly IPrediccionDA _da;
        private readonly IModeloAdopcion _modelo;
        private readonly IAnimalDA _animalDA;
        private readonly IAdoptanteDA _adoptanteDA;
        private readonly ISolicitudDA _solicitudDA;
        private readonly TimeProvider _reloj;
        private readonly MlOpciones _opc;

        public PrediccionFlujo(IPrediccionDA da, IModeloAdopcion modelo, IAnimalDA animalDA, IAdoptanteDA adoptanteDA,
            ISolicitudDA solicitudDA, TimeProvider reloj, MlOpciones opc)
        {
            _da = da;
            _modelo = modelo;
            _animalDA = animalDA;
            _adoptanteDA = adoptanteDA;
            _solicitudDA = solicitudDA;
            _reloj = reloj;
            _opc = opc;
        }


        public async Task<ModeloInfo> EntrenarAsync(MlDtos.EntrenarDTO dto, CancellationToken ct)
        {
            IReadOnlyList<AdopcionDato> datos;
            if (dto.Origen == OrigenDatos.Real)
            {
                datos = (await _da.ObtenerHistoricoAsync(ct)).Select(AdopcionFeatureBuilder.Construir).ToList();
            }
            else
            {
                var tipos = await _da.ObtenerTiposViviendaAsync(ct);
                if (tipos.Count == 0) throw new ValidacionNegocioException("No hay tipos de vivienda registrados.");
                datos = GeneradorDatasetSintetico.Generar(dto.FilasSinteticas, dto.TasaDevolucion, tipos, dto.Semilla ?? 42);
            }

            var exitos = datos.Count(d => d.Exito);
            var devueltas = datos.Count - exitos;
            if (datos.Count < _opc.MinFilasEntrenamiento || exitos < _opc.MinFilasPorClase || devueltas < _opc.MinFilasPorClase)
                throw new ValidacionNegocioException(
                    $"Datos insuficientes: {datos.Count} filas ({exitos} exitosas, {devueltas} devueltas). " +
                    $"Mínimo {_opc.MinFilasEntrenamiento} filas y {_opc.MinFilasPorClase} por clase.");

            // Entrenar es CPU pura: fuera del hilo de la petición.
            return await Task.Run(() => _modelo.Entrenar(datos, dto.Origen.ToString()), ct);

        }

        public ModeloInfo ObtenerModeloInfo() => _modelo.Info ?? throw SinModelo();

        public async Task<MlDtos.PrediccionDto> PredecirParAsync(int animalId, int adoptanteId, CancellationToken ct)
        {
            ExigirModelo();
            var animal = await _animalDA.ObtenerPorIdAsync(animalId, ct) ?? throw new NoEncontradoException("Animal", animalId);
            var adoptante = await _adoptanteDA.ObtenerPorIdAsync(adoptanteId, ct) ?? throw new NoEncontradoException("Adoptante", adoptanteId);
            return Calcular(animal, adoptante, _reloj.GetUtcNow().UtcDateTime, null);

        }

        public async Task<MlDtos.PrediccionDto> PredecirSolicitudAsync(int solicitudId, CancellationToken ct)
        {
            ExigirModelo();
            var s = await _solicitudDA.ObtenerPorIdAsync(solicitudId, ct) ?? throw new NoEncontradoException("Solicitud", solicitudId);
            return Calcular(s.Animal, s.Adoptante, s.FechaSolicitud, solicitudId);   // misma referencia temporal que en el entrenamiento

        }

        private PrediccionDto Calcular(Animal animal, Adoptante adoptante, DateTime fechaRef, int? solicitudId)
        {
            var (p, info) = _modelo.Predecir(AdopcionFeatureBuilder.Construir(animal, adoptante, fechaRef));
            var nivel = p >= _opc.UmbralFavorable ? NivelPrediccion.Favorable
                      : p >= _opc.UmbralRiesgo ? NivelPrediccion.Intermedio
                      : NivelPrediccion.AltoRiesgo;
            var advertencia = info.Origen == nameof(OrigenDatos.Sintetico)
                ? "Modelo entrenado con datos sintéticos: resultado ilustrativo, no evidencia predictiva real."
                : null;

            return new PrediccionDto(solicitudId, animal.IdAnimal, adoptante.IdAdoptante, Math.Round(p, 4),
                Math.Round(p * 100, 1), nivel, info.Version, info.Origen, advertencia);
        }

        private void ExigirModelo() { if (_modelo.Info is null) throw SinModelo(); }
        private static ConflictoException SinModelo() =>
            new("No hay un modelo entrenado. Entrénalo primero (POST /api/ml/entrenar).");

    }
}
