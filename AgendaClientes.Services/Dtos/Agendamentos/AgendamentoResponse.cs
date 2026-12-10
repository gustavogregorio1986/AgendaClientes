using AgendaClientes.Domain.Enum;

namespace Service.DTOs.Agendamentos;

public record AgendamentoResponse(
    int Id,
    int ClienteId,
    string NomeCliente,
    string TelefoneCliente,
    string EnderecoCliente,
    DateTime DataHoraInicio,
    DateTime DataHoraFim,
    string TipoAtendimento,
    string? Observacoes,
    StatusAgendamento Status
);