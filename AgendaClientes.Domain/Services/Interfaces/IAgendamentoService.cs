using AgendaClientes.Domain.Entidades;

namespace AgendaClientes.Domain.Services.Interfaces;

public interface IAgendamentoService
{
    Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default);

    Task<bool> CancelarAsync(
    int id,
    CancellationToken ct = default);

    Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default);

    Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default);

    Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default);

    Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        CancellationToken ct = default);

    

    Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default);
}