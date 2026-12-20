namespace AgendaClientes.Domain.Messaging;

public interface IAgendaEventProducer
{
    Task PublishAgendamentoCriadoAsync(object payload, string agendamentoId, CancellationToken ct = default);
}