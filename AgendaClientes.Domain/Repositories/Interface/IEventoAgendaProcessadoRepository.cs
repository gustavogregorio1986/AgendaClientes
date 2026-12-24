using AgendaClientes.Domain.Eventos;

namespace AgendaClientes.Repository.Interfaces;

public interface IEventoAgendaProcessadoRepository
{
    Task<bool> ExistePorEventoIdAsync(Guid eventoId, CancellationToken ct = default);
    Task AdicionarAsync(EventoAgendaProcessado evento, CancellationToken ct = default);
}