using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Repositories.Interfaces;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Service;
using Moq;
using Xunit;

namespace AgendaClientes.Tests;

public class AgendamentoServiceTests
{
    private readonly Mock<IAgendamentoRepository> _repositoryMock;
    private readonly IAgendamentoService _service;

    public AgendamentoServiceTests()
    {
        _repositoryMock = new Mock<IAgendamentoRepository>();
        _service = new AgendamentoService(_repositoryMock.Object);
    }

    [Fact]
    public async Task ObterVisaoAsync_ModoDiaComData_DeveCalcularInicioEFimDoDia()
    {
        var data = new DateOnly(2026, 12, 16);
        DateTime? inicioCapturado = null;
        DateTime? fimCapturado = null;
        IReadOnlyList<Agendamento> retornoEsperado = Array.Empty<Agendamento>();

        _repositoryMock
            .Setup(r => r.ObterItensVisaoAsync(
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                "Maria",
                It.IsAny<CancellationToken>()))
            .Callback<DateTime, DateTime, string?, CancellationToken>((inicio, fim, _, _) =>
            {
                inicioCapturado = inicio;
                fimCapturado = fim;
            })
            .ReturnsAsync(retornoEsperado);

        var resultado = await _service.ObterVisaoAsync("dia", data, "Maria", CancellationToken.None);

        Assert.Equal<DateTime?>(new DateTime(2026, 12, 16, 0, 0, 0), inicioCapturado);
        Assert.Equal<DateTime?>(new DateTime(2026, 12, 17, 0, 0, 0), fimCapturado);
        Assert.Same(retornoEsperado, resultado);

        _repositoryMock.Verify(r => r.ObterItensVisaoAsync(
            new DateTime(2026, 12, 16, 0, 0, 0),
            new DateTime(2026, 12, 17, 0, 0, 0),
            "Maria",
            CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task ObterVisaoAsync_ModoSemana_DeveIniciarNaSegundaEFimEmSeteDias()
    {
        var data = new DateOnly(2026, 12, 18); // Sexta-feira -> segunda-feira da mesma semana é 2026-12-14
        DateTime? inicioCapturado = null;
        DateTime? fimCapturado = null;
        string? buscaCapturada = null;
        IReadOnlyList<Agendamento> retornoEsperado = Array.Empty<Agendamento>();

        _repositoryMock
            .Setup(r => r.ObterItensVisaoAsync(
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                null,
                It.IsAny<CancellationToken>()))
            .Callback<DateTime, DateTime, string?, CancellationToken>((inicio, fim, buscaArg, _) =>
            {
                inicioCapturado = inicio;
                fimCapturado = fim;
                buscaCapturada = buscaArg;
            })
            .ReturnsAsync(retornoEsperado);

        var resultado = await _service.ObterVisaoAsync("semana", data, null, CancellationToken.None);

        Assert.Equal<DateTime?>(new DateTime(2026, 12, 14, 0, 0, 0), inicioCapturado);
        Assert.Equal<DateTime?>(new DateTime(2026, 12, 21, 0, 0, 0), fimCapturado);
        Assert.Null(buscaCapturada);
        Assert.Same(retornoEsperado, resultado);

        _repositoryMock.Verify(r => r.ObterItensVisaoAsync(
            new DateTime(2026, 12, 14, 0, 0, 0),
            new DateTime(2026, 12, 21, 0, 0, 0),
            null,
            CancellationToken.None), Times.Once);
    }
}