using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Domain.Services.Interfaces;

namespace AgendaClientes.Services.Service; // ajuste para o namespace do seu projeto de Service

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _repository;

    public AgendamentoService(IAgendamentoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default)
    {
        return await _repository.ListarAsync(dataInicio, dataFim, ct);
    }

    public async Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return await _repository.ObterPorIdAsync(id, ct);
    }

    public async Task<bool> CancelarAsync(
        int id,
        CancellationToken ct = default)
    {
        return await _repository.CancelarAsync(id, ct);
    }

    public async Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default)
    {
        if (agendamento.DataHoraFim <= agendamento.DataHoraInicio)
            throw new ArgumentException("A data/hora final deve ser maior que a inicial.");

        var clienteExiste = await _repository.ClienteExisteAsync(agendamento.ClienteId, ct);
        if (!clienteExiste)
            throw new KeyNotFoundException("Cliente não encontrado.");

        var existeConflito = await _repository.ExisteConflitoHorarioAsync(
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim,
            ignorarAgendamentoId: null,
            ct: ct);

        if (existeConflito)
            throw new InvalidOperationException("Já existe um agendamento nesse intervalo de horário.");

        agendamento.Id = 0;
        agendamento.Cliente = null;
        agendamento.TipoAtendimento = agendamento.TipoAtendimento.Trim();
        agendamento.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
            ? null
            : agendamento.Observacoes.Trim();
        agendamento.Status = StatusAgendamento.Agendado;

        return await _repository.CriarAsync(agendamento, ct);
    }

    public async Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        CancellationToken ct = default)
    {
        if (agendamento.DataHoraFim <= agendamento.DataHoraInicio)
            throw new ArgumentException("A data/hora final deve ser maior que a inicial.");

        var clienteExiste = await _repository.ClienteExisteAsync(agendamento.ClienteId, ct);
        if (!clienteExiste)
            throw new KeyNotFoundException("Cliente não encontrado.");

        var existente = await _repository.ObterPorIdAsync(id, ct);
        if (existente is null)
            return null;

        var existeConflito = await _repository.ExisteConflitoHorarioAsync(
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim,
            ignorarAgendamentoId: id,
            ct: ct);

        if (existeConflito)
            throw new InvalidOperationException("Já existe outro agendamento nesse intervalo de horário.");

        existente.ClienteId = agendamento.ClienteId;
        existente.Cliente = null;
        existente.DataHoraInicio = agendamento.DataHoraInicio;
        existente.DataHoraFim = agendamento.DataHoraFim;
        existente.TipoAtendimento = agendamento.TipoAtendimento.Trim();
        existente.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
            ? null
            : agendamento.Observacoes.Trim();
        existente.Status = agendamento.Status;

        return await _repository.AtualizarAsync(id, existente, ct);
    }

    public async Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default)
    {
        return await _repository.ExcluirAsync(id, ct);
    }

    public async Task<bool> ClienteExisteAsync(
         int clienteId,
         CancellationToken ct = default)
    {
        return await _repository.ClienteExisteAsync(clienteId, ct);
    }
}