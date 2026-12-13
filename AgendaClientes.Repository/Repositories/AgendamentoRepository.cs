using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Repositories.Interfaces;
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

    public async Task<IEnumerable<Agendamento>> ListarAsync(
        DateTime? dataInicio,
        DateTime? dataFim,
        CancellationToken ct = default)
    {
        var query = _context.Agendamentos
            .AsNoTracking()
            .Include(a => a.Cliente)
            .AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(a => a.DataHoraInicio >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(a => a.DataHoraFim <= dataFim.Value);

        return await query
            .OrderBy(a => a.DataHoraInicio)
            .ToListAsync(ct);
    }

    public async Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .AsNoTracking()
            .Include(a => a.Cliente)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default)
    {
        return await _context.Clientes
            .AsNoTracking()
            .AnyAsync(c => c.Id == clienteId, ct);
    }

    public async Task<bool> ExisteConflitoHorarioAsync(
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        int? ignorarAgendamentoId = null,
        CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .AsNoTracking()
            .AnyAsync(a =>
                a.Status != StatusAgendamento.Cancelado &&
                (!ignorarAgendamentoId.HasValue || a.Id != ignorarAgendamentoId.Value) &&
                a.DataHoraInicio < dataHoraFim &&
                a.DataHoraFim > dataHoraInicio,
                ct);
    }

    public async Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default)
    {
        await _context.Agendamentos.AddAsync(agendamento, ct);
        await _context.SaveChangesAsync(ct);
        return agendamento;
    }

    public async Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        string usuarioResponsavel,
        CancellationToken ct = default)
    {
        var existente = await _context.Agendamentos
            .FirstOrDefaultAsync(a => a.Id == id, ct);

        if (existente is null)
            return null;

        existente.ClienteId = agendamento.ClienteId;
        existente.DataHoraInicio = agendamento.DataHoraInicio;
        existente.DataHoraFim = agendamento.DataHoraFim;
        existente.TipoAtendimento = agendamento.TipoAtendimento;
        existente.Observacoes = agendamento.Observacoes;

        if (existente.Status != agendamento.Status)
        {
            existente.AlterarStatus(agendamento.Status, usuarioResponsavel);
        }

        await _context.SaveChangesAsync(ct);
        return existente;
    }

    public async Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default)
    {
        var existente = await _context.Agendamentos
            .FirstOrDefaultAsync(a => a.Id == id, ct);

        if (existente is null)
            return false;

        _context.Agendamentos.Remove(existente);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CancelarAsync(
        int id,
        string usuarioResponsavel,
        string? motivo = null,
        CancellationToken ct = default)
    {
        var existente = await _context.Agendamentos
            .FirstOrDefaultAsync(a => a.Id == id, ct);

        if (existente is null)
            return false;

        existente.AlterarStatus(StatusAgendamento.Cancelado, usuarioResponsavel, motivo);

        await _context.SaveChangesAsync(ct);
        return true;
    }
}