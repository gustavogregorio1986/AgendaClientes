using AgendaClientes.Domain.Enum;

namespace AgendaClientes.Domain.Entidades
{
    public class Agendamento
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; } = null!;

        public DateTime DataHoraInicio { get; set; }
        public DateTime DataHoraFim { get; set; }
        public string TipoAtendimento { get; set; } = string.Empty;
        public string? Observacoes { get; set; }
        public StatusAgendamento Status { get; set; } = StatusAgendamento.Agendado;
    }
}
