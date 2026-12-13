using AgendaClientes.Domain.Entities;

namespace AgendaClientes.Domain.Interfaces;

public interface IAgendaDisponibilidadeRepository
{
    Task<ConfiguracaoAgendaDia?> ObterPorDiaSemanaAsync(
        DayOfWeek diaSemana,
        CancellationToken ct = default);

    Task<IReadOnlyList<ConfiguracaoAgendaDia>> ListarConfiguracoesAsync(
        CancellationToken ct = default);

    Task<ConfiguracaoAgendaDia> SalvarConfiguracaoDiaAsync(
        ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default);

    Task<IReadOnlyList<BloqueioAgendaData>> ObterBloqueiosPorDataAsync(
        DateOnly data,
        CancellationToken ct = default);

    Task<IReadOnlyList<BloqueioAgendaData>> ListarBloqueiosAsync(
        CancellationToken ct = default);

    Task<BloqueioAgendaData> AdicionarBloqueioAsync(
        BloqueioAgendaData bloqueio,
        CancellationToken ct = default);

    Task<List<(DateTime Inicio, DateTime Fim)>> ObterIntervalosOcupadosPorDataAsync(
    DateOnly data,
    CancellationToken ct = default);

    Task<List<Agendamento>> ObterAgendamentosAtivosAsync(
        CancellationToken ct = default);

    Task RemoverBloqueioAsync(
        int id,
        CancellationToken ct = default);
}