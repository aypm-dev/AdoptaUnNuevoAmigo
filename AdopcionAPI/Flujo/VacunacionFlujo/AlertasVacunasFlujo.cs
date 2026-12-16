using Abstracciones.Vacunas;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Flujo.VacunacionFlujo;

/// <summary>
/// Detecta vacunas cuya próxima dosis vence en los próximos N días y emite alertas
/// evitando duplicar alertas ya activas para la misma combinación (Animal, TipoVacuna, Fecha).
/// </summary>
public class AlertasVacunasFlujo : IAlertasVacunasFlujo
{
    private static readonly ConcurrentDictionary<(int AnimalId, int TipoVacunaId, DateTime ProximaFecha), DateTime> AlertasEmitidas = new();

    private readonly IVacunacionDA _vacunacionDA;
    private readonly TimeProvider _reloj;
    private readonly ILogger<AlertasVacunasFlujo> _log;

    public AlertasVacunasFlujo(
        IVacunacionDA vacunacionDA,
        TimeProvider reloj,
        ILogger<AlertasVacunasFlujo> log)
    {
        _vacunacionDA = vacunacionDA;
        _reloj = reloj;
        _log = log;
    }

    public async Task<int> ProcesarProximasAVencerAsync(int diasAnticipacion = 7, CancellationToken ct = default)
    {
        var ahora = _reloj.GetUtcNow().UtcDateTime;
        var limite = ahora.AddDays(diasAnticipacion);

        // Limpia del caché alertas de dosis cuya fecha ya pasó
        foreach (var clave in AlertasEmitidas.Keys)
        {
            if (clave.ProximaFecha < ahora.Date)
                AlertasEmitidas.TryRemove(clave, out _);
        }

        var proximas = await _vacunacionDA.ObtenerProximasAVencerAsync(ahora, limite, ct);
        var nuevasAlertas = 0;

        foreach (var vac in proximas)
        {
            var clave = (vac.AnimalId, vac.TipoVacunaId, vac.ProximaDosis.Date);
            if (!AlertasEmitidas.TryAdd(clave, ahora))
                continue;

            nuevasAlertas++;
            _log.LogWarning(
                "ALERTA VACUNA PRÓXIMA: Animal '{Animal}' (Id {AnimalId}) - Vacuna '{Vacuna}' vence el {ProximaDosis:yyyy-MM-dd}.",
                vac.Animal?.Nombre ?? $"#{vac.AnimalId}",
                vac.AnimalId,
                vac.TipoVacuna?.Nombre ?? $"#{vac.TipoVacunaId}",
                vac.ProximaDosis);
        }

        return nuevasAlertas;
    }
}
