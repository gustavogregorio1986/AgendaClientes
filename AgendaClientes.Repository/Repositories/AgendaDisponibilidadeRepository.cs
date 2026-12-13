using System.Linq;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Interfaces;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Infrastructure.Repositories;

public sealed class AgendaDisponibilidadeRepository : IAgendaDisponibilidadeRepository
{
    private readonly AgendaClientesDbContext _db;

    public AgendaDisponibilidadeRepository(AgendaClientesDbContext db)
    {
        _db = db;
    }

    public Task<ConfiguracaoAgendaDia?> ObterPorDiaSemanaAsync(
        DayOfWeek diaSemana,
        CancellationToken ct = default)
    {
        return _db.ConfiguracoesAgendaDia
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DiaSemana == diaSemana, ct);
    }

    public async Task<IReadOnlyList<ConfiguracaoAgendaDia>> ListarConfiguracoesAsync(
        CancellationToken ct = default)
    {
        return await _db.ConfiguracoesAgendaDia
            .AsNoTracking()
            .OrderBy(x => x.DiaSemana)
            .ToListAsync(ct);
    }

    public async Task<ConfiguracaoAgendaDia> SalvarConfiguracaoDiaAsync(
        ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default)
    {
        var existente = await _db.ConfiguracoesAgendaDia
            .FirstOrDefaultAsync(x => x.DiaSemana == configuracao.DiaSemana, ct);

        if (existente is null)
        {
            await _db.ConfiguracoesAgendaDia.AddAsync(configuracao, ct);
            await _db.SaveChangesAsync(ct);
            return configuracao;
        }

        existente.AtendeNoDia = configuracao.AtendeNoDia;
        existente.HoraAbertura = configuracao.HoraAbertura;
        existente.HoraFechamento = configuracao.HoraFechamento;
        existente.InicioAlmoco = configuracao.InicioAlmoco;
        existente.FimAlmoco = configuracao.FimAlmoco;

        await _db.SaveChangesAsync(ct);
        return existente;
    }

    public async Task<IReadOnlyList<BloqueioAgendaData>> ObterBloqueiosPorDataAsync(
        DateOnly data,
        CancellationToken ct = default)
    {
        return await _db.BloqueiosAgendaData
            .AsNoTracking()
            .Where(x => x.Data == data)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BloqueioAgendaData>> ListarBloqueiosAsync(
        CancellationToken ct = default)
    {
        return await _db.BloqueiosAgendaData
            .AsNoTracking()
            .OrderBy(x => x.Data)
            .ToListAsync(ct);
    }

    public async Task<BloqueioAgendaData> AdicionarBloqueioAsync(
        BloqueioAgendaData bloqueio,
        CancellationToken ct = default)
    {
        await _db.BloqueiosAgendaData.AddAsync(bloqueio, ct);
        await _db.SaveChangesAsync(ct);
        return bloqueio;
    }

    public async Task<IReadOnlyList<(DateTime Inicio, DateTime Fim)>> ObterIntervalosOcupadosPorDataAsync(
        DateOnly data,
        CancellationToken ct = default)
    {
        var inicioDia = data.ToDateTime(TimeOnly.MinValue);
        var fimDia = data.ToDateTime(TimeOnly.MaxValue);

        var itens = await _db.Agendamentos
            .AsNoTracking()
            .Where(a => a.Status != StatusAgendamento.Cancelado
                     && a.DataHoraInicio < fimDia
                     && a.DataHoraFim > inicioDia)
            .Select(a => new { a.DataHoraInicio, a.DataHoraFim })
            .ToListAsync(ct);

        return itens.Select(x => (x.DataHoraInicio, x.DataHoraFim)).ToList();
    }

    public async Task RemoverBloqueioAsync(int id, CancellationToken ct = default)
    {
        var bloqueio = await _db.BloqueiosAgendaData
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (bloqueio is null) return;

        _db.BloqueiosAgendaData.Remove(bloqueio);
        await _db.SaveChangesAsync(ct);
    }
}