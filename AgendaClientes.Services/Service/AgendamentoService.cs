using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Interfaces;

namespace Service; // ou o namespace do seu projeto Service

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
        return await _repository.ObterTodosAsync(dataInicio, dataFim, ct);
    }

    public async Task<Agendamento?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _repository.ObterPorIdAsync(id, ct);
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
            null,
            ct);

        if (existeConflito)
            throw new InvalidOperationException("Já existe um agendamento nesse intervalo de horário.");

        // Garante que o banco gere o Id do agendamento e que o EF Core não tente inserir na tabela Clientes
        agendamento.Id = 0;
        agendamento.Cliente = null;

        agendamento.TipoAtendimento = agendamento.TipoAtendimento.Trim();
        agendamento.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
            ? null
            : agendamento.Observacoes.Trim();
        agendamento.Status = StatusAgendamento.Agendado;

        await _repository.AdicionarAsync(agendamento, ct);

        return (await _repository.ObterPorIdAsync(agendamento.Id, ct))!;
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
            id,
            ct);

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

        await _repository.AtualizarAsync(existente, ct);

        return await _repository.ObterPorIdAsync(id, ct);
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct = default)
    {
        var existente = await _repository.ObterPorIdAsync(id, ct);
        if (existente is null)
            return false;

        await _repository.RemoverAsync(existente, ct);
        return true;
    }
}