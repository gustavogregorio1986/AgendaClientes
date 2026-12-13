namespace AgendaClientes.Domain.Entities;

public sealed class BloqueioAgendaData
{
    public int Id { get; set; }
    public DateOnly Data { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public bool DiaInteiro { get; set; } = true;
    public TimeOnly? HoraInicio { get; set; }
    public TimeOnly? HoraFim { get; set; }

    public bool BloqueiaIntervalo(TimeOnly inicio, TimeOnly fim)
    {
        if (DiaInteiro) return true;
        if (HoraInicio is null || HoraFim is null) return false;

        return inicio < HoraFim && fim > HoraInicio;
    }
}