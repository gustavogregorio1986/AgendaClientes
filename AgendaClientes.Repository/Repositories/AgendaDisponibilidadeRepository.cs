using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Interfaces;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Infrastructure.Repositories;

public class AgendaDisponibilidadeRepository : IAgendaDisponibilidadeRepository
{
    private readonly AgendaClientesDbContext _context;

    public AgendaDisponibilidadeRepository(AgendaClientesDbContext context)
    {
        _context = context;
    }

    public Task<ConfiguracaoAgendaDia?> ObterPorDiaSemanaAsync(
        DayOfWeek diaSemana,
        CancellationToken ct = default)
    {
        return _context.ConfiguracoesAgendaDia
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DiaSemana == diaSemana, ct);
    }

    public async Task<IReadOnlyList<ConfiguracaoAgendaDia>> ListarConfiguracoesAsync(
        CancellationToken ct = default)
    {
        return await _context.ConfiguracoesAgendaDia
            .AsNoTracking()
            .OrderBy(x => x.DiaSemana)
            .ToListAsync(ct);
    }

    public async Task<List<(DateTime Inicio, DateTime Fim)>> ObterIntervalosOcupadosPorDataAsync(
    DateOnly data,
    CancellationToken ct = default)
    {
        var inicioDia = data.ToDateTime(TimeOnly.MinValue);
        var proximoDia = data.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var itens = await _context.Agendamentos
            .AsNoTracking()
            .Where(a => a.Status != StatusAgendamento.Cancelado
                && a.DataHoraInicio < proximoDia
                && a.DataHoraFim > inicioDia)
            .Select(a => new { a.DataHoraInicio, a.DataHoraFim })
            .ToListAsync(ct);

        return itens
            .Select(x => (x.DataHoraInicio, x.DataHoraFim))
            .ToList();
    }

    public async Task<ConfiguracaoAgendaDia> SalvarConfiguracaoDiaAsync(
        ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default)
    {
        var existente = await _context.ConfiguracoesAgendaDia
            .FirstOrDefaultAsync(x => x.DiaSemana == configuracao.DiaSemana, ct);

        if (existente is null)
        {
            await _context.ConfiguracoesAgendaDia.AddAsync(configuracao, ct);
            await _context.SaveChangesAsync(ct);
            return configuracao;
        }

        existente.AtendeNoDia = configuracao.AtendeNoDia;
        existente.HoraAbertura = configuracao.HoraAbertura;
        existente.HoraFechamento = configuracao.HoraFechamento;
        existente.InicioAlmoco = configuracao.InicioAlmoco;
        existente.FimAlmoco = configuracao.FimAlmoco;

        await _context.SaveChangesAsync(ct);
        return existente;
    }

    public async Task<IReadOnlyList<BloqueioAgendaData>> ObterBloqueiosPorDataAsync(
        DateOnly data,
        CancellationToken ct = default)
    {
        return await _context.BloqueiosAgendaData
            .AsNoTracking()
            .Where(x => x.Data == data)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BloqueioAgendaData>> ListarBloqueiosAsync(
        CancellationToken ct = default)
    {
        return await _context.BloqueiosAgendaData
            .AsNoTracking()
            .OrderBy(x => x.Data)
            .ToListAsync(ct);
    }

    public async Task<BloqueioAgendaData> AdicionarBloqueioAsync(
        BloqueioAgendaData bloqueio,
        CancellationToken ct = default)
    {
        await _context.BloqueiosAgendaData.AddAsync(bloqueio, ct);
        await _context.SaveChangesAsync(ct);
        return bloqueio;
    }

    public async Task<List<Agendamento>> ObterAgendamentosAtivosAsync(CancellationToken ct = default)
    {
        return await _context.Agendamentos
            .AsNoTracking()
            .Where(a => a.Status != StatusAgendamento.Cancelado)
            .ToListAsync(ct);
    }

    public async Task RemoverBloqueioAsync(int id, CancellationToken ct = default)
    {
        var bloqueio = await _context.BloqueiosAgendaData
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (bloqueio is null) return;

        _context.BloqueiosAgendaData.Remove(bloqueio);
        await _context.SaveChangesAsync(ct);
    }
}