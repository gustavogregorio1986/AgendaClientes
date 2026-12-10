using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Interfaces;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Infrastructure.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly AgendaClientesDbContext _context;

    public AgendamentoRepository(AgendaClientesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Agendamento>> ObterTodosAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default)
    {
        var query = _context.Agendamentos
            .AsNoTracking()
            .Include(a => a.Cliente)
                .ThenInclude(c => c.Endereco)
            .Include(a => a.Cliente)
                .ThenInclude(c => c.ListaTel)
            .AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(a => a.DataHoraInicio >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(a => a.DataHoraFim <= dataFim.Value);

        return await query
            .OrderBy(a => a.DataHoraInicio)
            .ToListAsync(ct);
    }

    public async Task<Agendamento?> ObterPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .Include(a => a.Cliente)
                .ThenInclude(c => c.Endereco)
            .Include(a => a.Cliente)
                .ThenInclude(c => c.ListaTel)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<bool> ClienteExisteAsync(int clienteId, CancellationToken ct = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .AnyAsync(c => c.Id == clienteId, ct);
    }

    public async Task<bool> ExisteConflitoHorarioAsync(
        DateTime inicio,
        DateTime fim,
        int? ignorarAgendamentoId = null,
        CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .AsNoTracking()
            .AnyAsync(a =>
                a.Status != StatusAgendamento.Cancelado &&
                (!ignorarAgendamentoId.HasValue || a.Id != ignorarAgendamentoId.Value) &&
                a.DataHoraInicio < fim &&
                a.DataHoraFim > inicio,
                ct);
    }

    public async Task AdicionarAsync(Agendamento agendamento, CancellationToken ct = default)
    {
        await _context.Agendamentos.AddAsync(agendamento, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task AtualizarAsync(Agendamento agendamento, CancellationToken ct = default)
    {
        _context.Agendamentos.Update(agendamento);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoverAsync(Agendamento agendamento, CancellationToken ct = default)
    {
        _context.Agendamentos.Remove(agendamento);
        await _context.SaveChangesAsync(ct);
    }
}