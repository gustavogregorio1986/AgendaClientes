using System.Text.Json;
using AgendaClientes.Domain.Messaging;
using Confluent.Kafka;

namespace AgendaClientes.Repository.Messaging;

public sealed class AgendaEventProducer : IAgendaEventProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private const string TopicName = "agenda.eventos";

    public AgendaEventProducer(string bootstrapServers)
    {
        var config = new ProducerConfig { BootstrapServers = bootstrapServers };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public Task PublishAgendamentoCriadoAsync(object payload, string agendamentoId, CancellationToken ct = default)
    {
        var message = new Message<string, string>
        {
            Key = agendamentoId,
            Value = JsonSerializer.Serialize(payload)
        };

        return _producer.ProduceAsync(TopicName, message, ct);
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}