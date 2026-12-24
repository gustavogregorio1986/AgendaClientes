namespace AgendaClientes.Services.Interfaces;

public interface IEventoAgendaIdempotenciaService
{
    Task<bool> TentarRegistrarEventoAsync(
        Guid eventoId,
        int agendamentoId,
        int tipoEvento,
        DateTime ocorridoEmUtc,
        string? motivoCancelamento = null,
        CancellationToken ct = default);
}