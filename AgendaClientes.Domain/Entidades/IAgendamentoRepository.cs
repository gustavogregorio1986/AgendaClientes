using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Enum;

namespace AgendaClientes.Domain.Interfaces;

public interface IAgendamentoRepository
{
    Task<IEnumerable<Agendamento>> ObterTodosAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default);

    Task<Agendamento?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ClienteExisteAsync(int clienteId, CancellationToken ct = default);
    Task<bool> ExisteConflitoHorarioAsync(
        DateTime inicio,
        DateTime fim,
        int? ignorarAgendamentoId = null,
        CancellationToken ct = default);

    Task AdicionarAsync(Agendamento agendamento, CancellationToken ct = default);
    Task AtualizarAsync(Agendamento agendamento, CancellationToken ct = default);
    Task RemoverAsync(Agendamento agendamento, CancellationToken ct = default);
}