using AgendaClientes.Domain.Entities;

namespace AgendaClientes.Application.Interfaces;

public interface IAgendaDisponibilidadeService
{
    Task ValidarDisponibilidadeAsync(
        DateTime dataHoraInicio,
        DateTime dataHoraFim,
        CancellationToken ct = default);

    Task<IReadOnlyList<ConfiguracaoAgendaDia>> ListarConfiguracoesAsync(
        CancellationToken ct = default);

    Task<ConfiguracaoAgendaDia> SalvarConfiguracaoDiaAsync(
        ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default);

    Task<IReadOnlyList<BloqueioAgendaData>> ListarBloqueiosAsync(
        CancellationToken ct = default);

    Task<BloqueioAgendaData> CriarBloqueioAsync(
        BloqueioAgendaData bloqueio,
        CancellationToken ct = default);

    Task RemoverBloqueioAsync(
        int id,
        CancellationToken ct = default);
}