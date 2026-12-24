namespace AgendaClientes.Domain.Calendario;

public sealed class ExpedienteConfig
{
    public TimeOnly Inicio { get; init; }
    public TimeOnly Fim { get; init; }
    public int CapacidadeDiaria { get; init; }

    public ExpedienteConfig(TimeOnly inicio, TimeOnly fim, int capacidadeDiaria)
    {
        Inicio = inicio;
        Fim = fim;
        CapacidadeDiaria = capacidadeDiaria;
    }

    public static ExpedienteConfig Padrao => new(new TimeOnly(9, 0), new TimeOnly(18, 0), 8);

    public bool EhDiaUtil(DateOnly data) =>
        data.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
}