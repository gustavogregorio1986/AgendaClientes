using AgendaClientes.Domain.Calendario;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Repository.Repositories; // ajuste o namespace conforme o seu projeto de Data/Repository

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly AgendaClientesDbContext _context; // ajuste para o nome do seu DbContext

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
            .Include(a => a.Cliente)
            .AsNoTracking()
            .AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(a => a.DataHoraInicio >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(a => a.DataHoraFim <= dataFim.Value);

        return await query
            .OrderBy(a => a.DataHoraInicio)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Agendamento>> ObterItensVisaoAsync(
        DateTime dataInicio,
        DateTime dataFim,
        string? busca,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Agendamentos
            .Include(a => a.Cliente)
            .AsNoTracking()
            .Where(a => a.DataHoraInicio >= dataInicio && a.DataHoraInicio < dataFim);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            query = query.Where(a =>
                (a.Cliente != null && a.Cliente.NomeCliente.Contains(termo)) ||
                a.TipoAtendimento.Contains(termo));
        }

        return await query
            .OrderBy(a => a.DataHoraInicio)
            .ToListAsync(cancellationToken);
    }

    public async Task<Agendamento?> ObterPorIdAsync(
        int id,
        CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .Include(a => a.Cliente)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<bool> ClienteExisteAsync(
        int clienteId,
        CancellationToken ct = default)
    {
        return await _context.Clientes
            .AnyAsync(c => c.Id == clienteId, ct);
    }

    public async Task<bool> ExisteConflitoHorarioAsync(
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        int? ignorarAgendamentoId,
        CancellationToken ct = default)
    {
        var query = _context.Agendamentos
            .AsNoTracking()
            .Where(a => dataHoraInicio < a.DataHoraFim && dataHoraFim > a.DataHoraInicio);

        if (ignorarAgendamentoId.HasValue)
            query = query.Where(a => a.Id != ignorarAgendamentoId.Value);

        return await query.AnyAsync(ct);
    }

    public async Task<Agendamento> CriarAsync(
        Agendamento agendamento,
        CancellationToken ct = default)
    {
        _context.Agendamentos.Add(agendamento);
        await _context.SaveChangesAsync(ct);
        return agendamento;
    }

    public async Task<Agendamento?> AtualizarAsync(
        int id,
        Agendamento agendamento,
        string usuarioResponsavel,
        CancellationToken ct = default)
    {
        var existente = await _context.Agendamentos.FindAsync(new object[] { id }, ct);
        if (existente is null)
            return null;

        _context.Entry(existente).CurrentValues.SetValues(agendamento);
        existente.Id = id;
        await _context.SaveChangesAsync(ct);
        return existente;
    }

    public async Task<bool> ExcluirAsync(
        int id,
        CancellationToken ct = default)
    {
        var existente = await _context.Agendamentos.FindAsync(new object[] { id }, ct);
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
        var existente = await _context.Agendamentos.FindAsync(new object[] { id }, ct);
        if (existente is null)
            return false;

        // Se a entidade Agendamento tiver status/observações, atualize aqui antes de salvar
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<ExpedienteConfig>> ObterEventosPorPeriodoAsync(
        DateTime inicio,
        DateTime fim,
        CancellationToken ct = default)
    {
        // Se ainda não existe tabela de expediente no DbAgendaClientesContext,
        // devolva a configuração padrão por dia do período (ou ajuste o nome do método).
        var dias = (fim.Date - inicio.Date).Days + 1;
        if (dias <= 0)
            return Array.Empty<ExpedienteConfig>();

        var padrao = ExpedienteConfig.Padrao;

        return Enumerable.Range(0, dias)
            .Select(_ => new ExpedienteConfig(padrao.Inicio, padrao.Fim, padrao.CapacidadeDiaria))
            .ToList();
    }

    public async Task<IReadOnlyList<Agendamento>> ObterPorMesAsync(
         DateTime inicio,
         DateTime fim,
         CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .AsNoTracking()
            .Where(a => a.DataHoraInicio >= inicio && a.DataHoraInicio < fim)
            .OrderBy(a => a.DataHoraInicio)
            .ToListAsync(ct);
    }
}