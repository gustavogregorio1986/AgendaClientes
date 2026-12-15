using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Domain.Services.Interfaces;

namespace AgendaClientes.Services.Service;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _repository;

    public AgendamentoService(IAgendamentoRepository repository)
    {
        _repository = repository;
    }

    // --- Consultas ---

    public Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default)
        => _repository.ListarAsync(dataInicio, dataFim, ct);

    public Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default)
        => _repository.ObterPorIdAsync(id, ct);

    public Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default)
        => _repository.ClienteExisteAsync(clienteId, ct);

    public async Task<IReadOnlyList<Agendamento>> ObterVisaoAsync(
        string modo,
        DateOnly? data,
        string? busca,
        CancellationToken cancellationToken = default)
    {
        var dataBase = data ?? DateOnly.FromDateTime(DateTime.Today);
        var modoNormalizado = modo?.Trim().ToLowerInvariant() == "semana" ? "semana" : "dia";

        DateTime inicioPeriodo;
        DateTime fimPeriodo;

        if (modoNormalizado == "semana")
        {
            int diasDesdeSegunda = ((int)dataBase.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var inicioSemana = dataBase.AddDays(-diasDesdeSegunda);
            inicioPeriodo = inicioSemana.ToDateTime(TimeOnly.MinValue);
            fimPeriodo = inicioSemana.AddDays(7).ToDateTime(TimeOnly.MinValue);
        }
        else
        {
            inicioPeriodo = dataBase.ToDateTime(TimeOnly.MinValue);
            fimPeriodo = dataBase.AddDays(1).ToDateTime(TimeOnly.MinValue);
        }

        return await _repository.ObterItensVisaoAsync(
    inicioPeriodo,
    fimPeriodo,
    busca,
    cancellationToken);
    }

    // --- Comandos ---

    public async Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default)
    {
        await ValidarAgendamentoAsync(
            agendamento.ClienteId,
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim,
            ignorarAgendamentoId: null,
            ct);

        agendamento.Id = 0;
        agendamento.Cliente = null;
        NormalizarCampos(agendamento);

        return await _repository.CriarAsync(agendamento, ct);
    }

    public async Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        string usuarioResponsavel,
        CancellationToken ct = default)
    {
        var existente = await _repository.ObterPorIdAsync(id, ct);
        if (existente is null)
            return null;

        await ValidarAgendamentoAsync(
            agendamento.ClienteId,
            agendamento.DataHoraInicio,
            agendamento.DataHoraFim,
            ignorarAgendamentoId: id,
            ct);

        existente.ClienteId = agendamento.ClienteId;
        existente.Cliente = null;
        existente.DataHoraInicio = agendamento.DataHoraInicio;
        existente.DataHoraFim = agendamento.DataHoraFim;
        NormalizarCampos(existente, agendamento.TipoAtendimento, agendamento.Observacoes);

        return await _repository.AtualizarAsync(id, existente, usuarioResponsavel, ct);
    }

    public Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default)
        => _repository.ExcluirAsync(id, ct);

    // --- Ações de status ---

    public Task<bool> CancelarAsync(
        int id,
        string usuarioResponsavel,
        string? motivo = null,
        CancellationToken ct = default)
        => _repository.CancelarAsync(id, usuarioResponsavel, motivo, ct);

    // --- Auxiliares privados ---

    private async Task ValidarAgendamentoAsync(
        int clienteId,
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        int? ignorarAgendamentoId,
        CancellationToken ct)
    {
        if (dataHoraFim <= dataHoraInicio)
            throw new ArgumentException("A data/hora final deve ser maior que a inicial.");

        var clienteExiste = await _repository.ClienteExisteAsync(clienteId, ct);
        if (!clienteExiste)
            throw new KeyNotFoundException("Cliente não encontrado.");

        var existeConflito = await _repository.ExisteConflitoHorarioAsync(
            dataHoraInicio,
            dataHoraFim,
            ignorarAgendamentoId,
            ct);

        if (existeConflito)
            throw new InvalidOperationException(
                ignorarAgendamentoId.HasValue
                    ? "Já existe outro agendamento nesse intervalo de horário."
                    : "Já existe um agendamento nesse intervalo de horário.");
    }

    private static void NormalizarCampos(Agendamento agendamento)
    {
        agendamento.TipoAtendimento = agendamento.TipoAtendimento?.Trim() ?? string.Empty;
        agendamento.Observacoes = string.IsNullOrWhiteSpace(agendamento.Observacoes)
            ? null
            : agendamento.Observacoes.Trim();
    }

    private static void NormalizarCampos(
        Agendamento destino,
        string tipoAtendimento,
        string? observacoes)
    {
        destino.TipoAtendimento = tipoAtendimento?.Trim() ?? string.Empty;
        destino.Observacoes = string.IsNullOrWhiteSpace(observacoes)
            ? null
            : observacoes.Trim();
    }
}