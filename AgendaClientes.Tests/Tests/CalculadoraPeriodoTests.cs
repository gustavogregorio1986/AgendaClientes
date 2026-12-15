using Xunit;

namespace AgendaClientes.Tests; // ajuste para o namespace do seu projeto de testes

public class CalculadoraPeriodoTests
{
    [Theory]
    [InlineData("dia", "2026-12-16", "2026-12-16T00:00:00", "2026-12-17T00:00:00")]
    [InlineData("semana", "2026-12-18", "2026-12-14T00:00:00", "2026-12-21T00:00:00")]
    public void CalcularIntervalo_DeveRetornarInicioEFimEsperados(
        string modo,
        string dataIso,
        string inicioEsperadoIso,
        string fimEsperadoIso)
    {
        var data = DateOnly.Parse(dataIso);
        var inicioEsperado = DateTime.Parse(inicioEsperadoIso);
        var fimEsperado = DateTime.Parse(fimEsperadoIso);

        var (inicio, fim) = CalcularIntervalo(modo, data);

        Assert.Equal(inicioEsperado, inicio);
        Assert.Equal(fimEsperado, fim);
    }

    private static (DateTime Inicio, DateTime Fim) CalcularIntervalo(string modo, DateOnly data)
    {
        if (string.Equals(modo, "semana", StringComparison.OrdinalIgnoreCase))
        {
            int diasDesdeSegunda = ((int)data.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var segunda = data.AddDays(-diasDesdeSegunda);
            return (segunda.ToDateTime(TimeOnly.MinValue), segunda.AddDays(7).ToDateTime(TimeOnly.MinValue));
        }

        return (data.ToDateTime(TimeOnly.MinValue), data.AddDays(1).ToDateTime(TimeOnly.MinValue));
    }
}