using System;

namespace AgendaClientes.Domain.Exceptions
{
    public class ConflitoAgendamentoException : Exception
    {
        public ConflitoAgendamentoException()
            : base("Já existe um agendamento ativo para este horário.")
        {
        }

        public ConflitoAgendamentoException(string message)
            : base(message)
        {
        }

        public ConflitoAgendamentoException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}