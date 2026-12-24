using AgendaClientes.Data;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Eventos;
using AgendaClientes.Infrastructure.Data;
using AgendaClientes.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Repository;

public class EventoAgendaProcessadoRepository : IEventoAgendaProcessadoRepository
{
    private readonly AgendaClientesDbContext _context;

    public EventoAgendaProcessadoRepository(AgendaClientesDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistePorEventoIdAsync(Guid eventoId, CancellationToken ct = default) =>
        _context.EventosAgendaProcessados
            .AsNoTracking()
            .AnyAsync(x => x.EventoId == eventoId, ct);

    public async Task AdicionarAsync(EventoAgendaProcessado evento, CancellationToken ct = default)
    {
        await _context.EventosAgendaProcessados.AddAsync(evento, ct);
        await _context.SaveChangesAsync(ct);
    }
}