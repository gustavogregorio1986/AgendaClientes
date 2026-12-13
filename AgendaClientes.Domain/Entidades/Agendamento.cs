using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Enum;

namespace AgendaClientes.Domain.Entities;

public class Agendamento
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }

    public string TipoAtendimento { get; set; } = string.Empty;
    public string? Observacoes { get; set; }

    public StatusAgendamento Status { get; private set; } = StatusAgendamento.Agendado;

    public string? AlteradoPor { get; private set; }
    public DateTime? AlteradoEm { get; private set; }

    public string? CanceladoPor { get; private set; }
    public DateTime? CanceladoEm { get; private set; }
    public string? MotivoCancelamento { get; private set; }

    public void AlterarStatus(StatusAgendamento novoStatus, string usuarioResponsavel, string? motivo = null)
    {
        if (Status == novoStatus)
            throw new InvalidOperationException("O agendamento já está com esse status.");

        var transicaoValida = (Status, novoStatus) switch
        {
            (StatusAgendamento.Agendado, StatusAgendamento.Confirmado) => true,
            (StatusAgendamento.Agendado, StatusAgendamento.Cancelado) => true,
            (StatusAgendamento.Confirmado, StatusAgendamento.Concluido) => true,
            (StatusAgendamento.Confirmado, StatusAgendamento.Cancelado) => true,
            _ => false
        };

        if (!transicaoValida)
            throw new InvalidOperationException($"Não é permitido alterar o status de {Status} para {novoStatus}.");

        var agora = DateTime.UtcNow;
        Status = novoStatus;
        AlteradoPor = usuarioResponsavel;
        AlteradoEm = agora;

        if (novoStatus == StatusAgendamento.Cancelado)
        {
            CanceladoPor = usuarioResponsavel;
            CanceladoEm = agora;
            MotivoCancelamento = motivo;
        }
    }
}