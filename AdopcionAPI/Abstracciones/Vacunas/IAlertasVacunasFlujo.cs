namespace Abstracciones.Vacunas;

/// <summary>
/// Procesa la detección periódica de vacunas próximas a vencer para generar alertas sin duplicados.
/// </summary>
public interface IAlertasVacunasFlujo
{
    Task<int> ProcesarProximasAVencerAsync(int diasAnticipacion = 7, CancellationToken ct = default);
}
