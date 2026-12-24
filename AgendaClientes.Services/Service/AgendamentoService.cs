using AgendaClientes.Domain.Calendario;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Messaging; // onde você criou IAgendaEventProducer
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Domain.Services.Interfaces;

namespace AgendaClientes.Services.Service;

public class AgendamentoService : IAgendamentoService
{
    private readonly IAgendamentoRepository _repository;
    private readonly IAgendaEventProducer? _eventProducer;

    public AgendamentoService(
        IAgendamentoRepository repository,
        IAgendaEventProducer? eventProducer = null)
    {
        _repository = repository;
        _eventProducer = eventProducer;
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

        var criado = await _repository.CriarAsync(agendamento, ct);

        await PublicarEventoSeguroAsync(
            new
            {
                EventId = Guid.NewGuid(),
                EventType = "AgendamentoCriado",
                AgendamentoId = criado.Id,
                ClienteId = criado.ClienteId,
                DataHoraInicio = criado.DataHoraInicio,
                DataHoraFim = criado.DataHoraFim,
                TipoAtendimento = criado.TipoAtendimento,
                OccurredAtUtc = DateTime.UtcNow
            },
            criado.Id.ToString(),
            ct);

        return criado;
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

        var atualizado = await _repository.AtualizarAsync(id, existente, usuarioResponsavel, ct);

        if (atualizado is not null)
        {
            await PublicarEventoSeguroAsync(
                new
                {
                    EventId = Guid.NewGuid(),
                    EventType = "AgendamentoAtualizado",
                    AgendamentoId = atualizado.Id,
                    ClienteId = atualizado.ClienteId,
                    DataHoraInicio = atualizado.DataHoraInicio,
                    DataHoraFim = atualizado.DataHoraFim,
                    UsuarioResponsavel = usuarioResponsavel,
                    OccurredAtUtc = DateTime.UtcNow
                },
                atualizado.Id.ToString(),
                ct);
        }

        return atualizado;
    }

    public Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default)
        => _repository.ExcluirAsync(id, ct);

    // --- Ações de status ---

    public async Task<bool> CancelarAsync(
        int id,
        string usuarioResponsavel,
        string? motivo = null,
        CancellationToken ct = default)
    {
        var cancelado = await _repository.CancelarAsync(id, usuarioResponsavel, motivo, ct);

        if (cancelado)
        {
            await PublicarEventoSeguroAsync(
                new
                {
                    EventId = Guid.NewGuid(),
                    EventType = "AgendamentoCancelado",
                    AgendamentoId = id,
                    UsuarioResponsavel = usuarioResponsavel,
                    Motivo = motivo,
                    OccurredAtUtc = DateTime.UtcNow
                },
                id.ToString(),
                ct);
        }

        return cancelado;
    }

    // --- Auxiliares privados ---

    private async Task PublicarEventoSeguroAsync(
        object payload,
        string agendamentoId,
        CancellationToken ct)
    {
        if (_eventProducer is null)
            return;

        try
        {
            await _eventProducer.PublishAgendamentoCriadoAsync(payload, agendamentoId, ct);
        }
        catch
        {
            // Opcional: injetar ILogger<AgendamentoService> para registrar falha de publicação
            // sem abortar a operação já persistida no SQL Server.
        }
    }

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

    public async Task<IReadOnlyList<Agendamento>> ObterPorMesAsync(
    int ano,
    int mes,
    CancellationToken ct = default)
    {
        if (mes is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(mes), "O mês deve estar entre 1 e 12.");

        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await _repository.ObterPorMesAsync(inicio, fim, ct);
    }


}