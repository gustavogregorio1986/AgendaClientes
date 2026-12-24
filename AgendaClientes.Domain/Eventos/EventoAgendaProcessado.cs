using AgendaClientes.Domain.Enum;

namespace AgendaClientes.Domain.Eventos;

public sealed class EventoAgendaProcessado
{
    private EventoAgendaProcessado() { }

    private EventoAgendaProcessado(
        Guid id,
        Guid eventoId,
        int agendamentoId,
        TipoEventoAgenda tipoEvento,
        DateTime ocorridoEmUtc,
        DateTime processadoEmUtc,
        string? motivoCancelamento)
    {
        Id = id;
        EventoId = eventoId;
        AgendamentoId = agendamentoId;
        TipoEvento = tipoEvento;
        OcorridoEmUtc = ocorridoEmUtc;
        ProcessadoEmUtc = processadoEmUtc;
        MotivoCancelamento = motivoCancelamento;
    }

    public static EventoAgendaProcessado Criar(
        Guid eventoId,
        int agendamentoId,
        TipoEventoAgenda tipoEvento,
        DateTime ocorridoEmUtc,
        DateTime processadoEmUtc,
        string? motivoCancelamento = null)
    {
        if (eventoId == Guid.Empty)
            throw new ArgumentException("EventoId é obrigatório.", nameof(eventoId));

        if (agendamentoId <= 0)
            throw new ArgumentException("AgendamentoId deve ser maior que zero.", nameof(agendamentoId));

        if (!System.Enum.IsDefined(tipoEvento))
            throw new ArgumentOutOfRangeException(nameof(tipoEvento), "Tipo de evento inválido.");

        if (ocorridoEmUtc == default)
            throw new ArgumentException("OcorridoEmUtc é obrigatório.", nameof(ocorridoEmUtc));

        if (processadoEmUtc == default)
            throw new ArgumentException("ProcessadoEmUtc é obrigatório.", nameof(processadoEmUtc));

        var motivoNormalizado = motivoCancelamento?.Trim();
        if (tipoEvento == TipoEventoAgenda.Cancelado && string.IsNullOrWhiteSpace(motivoNormalizado))
            throw new ArgumentException("Motivo é obrigatório para evento de cancelamento.", nameof(motivoCancelamento));

        return new EventoAgendaProcessado(
            Guid.NewGuid(),
            eventoId,
            agendamentoId,
            tipoEvento,
            DateTime.SpecifyKind(ocorridoEmUtc, DateTimeKind.Utc),
            DateTime.SpecifyKind(processadoEmUtc, DateTimeKind.Utc),
            motivoNormalizado);
    }

    public Guid Id { get; private set; }
    public Guid EventoId { get; private set; }
    public int AgendamentoId { get; private set; }
    public TipoEventoAgenda TipoEvento { get; private set; }
    public DateTime OcorridoEmUtc { get; private set; }
    public DateTime ProcessadoEmUtc { get; private set; }
    public string? MotivoCancelamento { get; private set; }
}