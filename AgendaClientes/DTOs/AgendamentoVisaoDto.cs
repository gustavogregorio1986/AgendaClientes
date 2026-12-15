namespace AgendaClientes.DTOs
{
    public record AgendamentoVisaoDto(
    int Id,
    DateTime DataHoraInicio,
    DateTime DataHoraFim,
    string Status,
    int ClienteId,
    string ClienteNome,
    string? ClienteTelefone,
    int? ProfissionalId,
    string? ProfissionalNome,
    string? Observacao
);
}
