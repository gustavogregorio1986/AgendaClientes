namespace AgendaClientes.Application.DTOs;

public sealed class SlotDisponivelDto
{
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFim { get; set; }
}