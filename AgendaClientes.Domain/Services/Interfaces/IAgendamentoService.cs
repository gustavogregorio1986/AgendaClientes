using AgendaClientes.Domain.Calendario;
using AgendaClientes.Domain.Entities;

namespace AgendaClientes.Domain.Services.Interfaces;

public interface IAgendamentoService
{
    Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default);

    Task<IReadOnlyList<Agendamento>> ObterVisaoAsync(
        string modo,
        DateOnly? data,
        string? busca,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Agendamento>> ObterPorMesAsync(
        int ano,
        int mes,
        CancellationToken ct = default);

    Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default);

    Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default);

    Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default);

    Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        string usuarioResponsavel,
        CancellationToken ct = default);

    Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default);

    Task<bool> CancelarAsync(
        int id,
        string usuarioResponsavel,
        string? motivo = null,
        CancellationToken ct = default);
}