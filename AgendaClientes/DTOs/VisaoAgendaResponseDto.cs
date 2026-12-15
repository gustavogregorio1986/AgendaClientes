namespace AgendaClientes.DTOs
{
    public record VisaoAgendaResponseDto(
     string Modo,
     DateTime DataInicio,
     DateTime DataFim,
     int Total,
     IReadOnlyList<AgendamentoVisaoDto> Itens
 );
}
