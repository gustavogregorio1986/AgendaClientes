using AgendaClientes.Application.Interfaces;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Interfaces;

namespace AgendaClientes.Application.Services;

public sealed class AgendaDisponibilidadeService : IAgendaDisponibilidadeService
{
    private readonly IAgendaDisponibilidadeRepository _disponibilidadeRepository;

    public AgendaDisponibilidadeService(IAgendaDisponibilidadeRepository disponibilidadeRepository)
    {
        _disponibilidadeRepository = disponibilidadeRepository;
    }

    public async Task ValidarDisponibilidadeAsync(
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        CancellationToken ct = default)
    {
        if (dataHoraFim <= dataHoraInicio)
            throw new InvalidOperationException("O horário de término deve ser maior que o de início.");

        if (DateOnly.FromDateTime(dataHoraInicio) != DateOnly.FromDateTime(dataHoraFim))
            throw new InvalidOperationException("O agendamento deve iniciar e terminar no mesmo dia.");

        var data = DateOnly.FromDateTime(dataHoraInicio);
        var horaInicio = TimeOnly.FromDateTime(dataHoraInicio);
        var horaFim = TimeOnly.FromDateTime(dataHoraFim);

        var bloqueios = await _disponibilidadeRepository.ObterBloqueiosPorDataAsync(data, ct);
        var bloqueioAtivo = bloqueios.FirstOrDefault(b => b.BloqueiaIntervalo(horaInicio, horaFim));
        if (bloqueioAtivo is not null)
            throw new InvalidOperationException($"Data/horário bloqueado: {bloqueioAtivo.Motivo}.");

        var regraDia = await _disponibilidadeRepository.ObterPorDiaSemanaAsync(dataHoraInicio.DayOfWeek, ct);
        if (regraDia is null || !regraDia.PermiteIntervalo(horaInicio, horaFim))
            throw new InvalidOperationException("Horário fora do expediente ou dentro do intervalo de almoço.");
    }

    public Task<IReadOnlyList<ConfiguracaoAgendaDia>> ListarConfiguracoesAsync(
        CancellationToken ct = default)
        => _disponibilidadeRepository.ListarConfiguracoesAsync(ct);

    public Task<ConfiguracaoAgendaDia> SalvarConfiguracaoDiaAsync(
        ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default)
    {
        if (configuracao.AtendeNoDia && configuracao.HoraFechamento <= configuracao.HoraAbertura)
            throw new InvalidOperationException("A hora de fechamento deve ser maior que a hora de abertura.");

        var temInicioAlmoco = configuracao.InicioAlmoco.HasValue;
        var temFimAlmoco = configuracao.FimAlmoco.HasValue;

        if (temInicioAlmoco != temFimAlmoco)
            throw new InvalidOperationException("Informe tanto o início quanto o fim do horário de almoço ou deixe ambos vazios.");

        if (temInicioAlmoco && configuracao.FimAlmoco <= configuracao.InicioAlmoco)
            throw new InvalidOperationException("O fim do horário de almoço deve ser maior que o início.");

        return _disponibilidadeRepository.SalvarConfiguracaoDiaAsync(configuracao, ct);
    }

    public Task<IReadOnlyList<BloqueioAgendaData>> ListarBloqueiosAsync(
        CancellationToken ct = default)
        => _disponibilidadeRepository.ListarBloqueiosAsync(ct);

    public Task<BloqueioAgendaData> CriarBloqueioAsync(
        BloqueioAgendaData bloqueio,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(bloqueio.Motivo))
            throw new InvalidOperationException("O motivo do bloqueio é obrigatório.");

        if (!bloqueio.DiaInteiro)
        {
            if (bloqueio.HoraInicio is null || bloqueio.HoraFim is null)
                throw new InvalidOperationException("Para bloqueio parcial, informe HoraInicio e HoraFim.");

            if (bloqueio.HoraFim <= bloqueio.HoraInicio)
                throw new InvalidOperationException("A hora de fim do bloqueio deve ser maior que a hora de início.");
        }

        return _disponibilidadeRepository.AdicionarBloqueioAsync(bloqueio, ct);
    }

    public Task RemoverBloqueioAsync(int id, CancellationToken ct = default)
        => _disponibilidadeRepository.RemoverBloqueioAsync(id, ct);
}