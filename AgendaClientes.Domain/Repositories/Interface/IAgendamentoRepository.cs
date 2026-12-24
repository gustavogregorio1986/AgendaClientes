using AgendaClientes.Domain.Calendario;
using AgendaClientes.Domain.Entities;

namespace AgendaClientes.Domain.Repositories.Interfaces;

public interface IAgendamentoRepository
{
    Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default);

    Task<IReadOnlyList<Agendamento>> ObterPorMesAsync(
        DateTime inicio,
        DateTime fim,
        CancellationToken ct = default);

    Task<IReadOnlyList<Agendamento>> ObterItensVisaoAsync(
        DateTime dataInicio,
        DateTime dataFim,
        string? busca,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpedienteConfig>> ObterEventosPorPeriodoAsync(
        DateTime inicio,
        DateTime fim,
        CancellationToken ct = default);

    Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default);

    Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default);

    Task<bool> ExisteConflitoHorarioAsync(
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        int? ignorarAgendamentoId,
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