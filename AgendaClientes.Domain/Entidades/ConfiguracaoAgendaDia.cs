namespace AgendaClientes.Domain.Entities;

public sealed class ConfiguracaoAgendaDia
{
    public int Id { get; set; }
    public DayOfWeek DiaSemana { get; set; }
    public bool AtendeNoDia { get; set; }
    public TimeOnly HoraAbertura { get; set; }
    public TimeOnly HoraFechamento { get; set; }
    public TimeOnly? InicioAlmoco { get; set; }
    public TimeOnly? FimAlmoco { get; set; }

    public bool PermiteIntervalo(TimeOnly inicio, TimeOnly fim)
    {
        if (!AtendeNoDia) return false;
        if (inicio < HoraAbertura || fim > HoraFechamento) return false;

        if (InicioAlmoco is not null && FimAlmoco is not null &&
            inicio < FimAlmoco && fim > InicioAlmoco)
        {
            return false;
        }

        return true;
    }
}