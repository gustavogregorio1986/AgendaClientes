using AgendaClientes.Application.Interfaces;
using AgendaClientes.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.API.Controllers; // ajuste o namespace se for outro

[ApiController]
[Route("api/[controller]")]
public class AgendaDisponibilidadeController : ControllerBase
{
    private readonly IAgendaDisponibilidadeService _disponibilidadeService;

    public AgendaDisponibilidadeController(IAgendaDisponibilidadeService disponibilidadeService)
    {
        _disponibilidadeService = disponibilidadeService;
    }

    [HttpGet("horarios-disponiveis")]
    public async Task<IActionResult> ObterHorariosDisponiveis(
        [FromQuery] DateOnly data,
        [FromQuery] int duracaoMinutos = 30,
        [FromQuery] int intervaloPassoMinutos = 30,
        CancellationToken ct = default)
    {
        try
        {
            var horarios = await _disponibilidadeService.ObterHorariosDisponiveisAsync(
                data,
                duracaoMinutos,
                intervaloPassoMinutos,
                ct);

            return Ok(horarios);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("validar")]
    public async Task<IActionResult> ValidarDisponibilidade(
        [FromQuery] DateTime dataHoraInicio,
        [FromQuery] DateTime dataHoraFim,
        CancellationToken ct = default)
    {
        try
        {
            await _disponibilidadeService.ValidarDisponibilidadeAsync(
                dataHoraInicio,
                dataHoraFim,
                ct);

            return Ok(new { disponivel = true });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { disponivel = false, mensagem = ex.Message });
        }
    }

    [HttpGet("configuracoes")]
    public async Task<IActionResult> ListarConfiguracoes(CancellationToken ct = default)
    {
        var configs = await _disponibilidadeService.ListarConfiguracoesAsync(ct);
        return Ok(configs);
    }

    [HttpPut("configuracoes")]
    public async Task<IActionResult> SalvarConfiguracaoDia(
        [FromBody] ConfiguracaoAgendaDia configuracao,
        CancellationToken ct = default)
    {
        try
        {
            var salva = await _disponibilidadeService.SalvarConfiguracaoDiaAsync(configuracao, ct);
            return Ok(salva);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet("bloqueios")]
    public async Task<IActionResult> ListarBloqueios(CancellationToken ct = default)
    {
        var bloqueios = await _disponibilidadeService.ListarBloqueiosAsync(ct);
        return Ok(bloqueios);
    }

    [HttpPost("bloqueios")]
    public async Task<IActionResult> CriarBloqueio(
        [FromBody] BloqueioAgendaData bloqueio,
        CancellationToken ct = default)
    {
        try
        {
            var criado = await _disponibilidadeService.CriarBloqueioAsync(bloqueio, ct);
            return Ok(criado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("bloqueios/{id:int}")]
    public async Task<IActionResult> RemoverBloqueio(int id, CancellationToken ct = default)
    {
        await _disponibilidadeService.RemoverBloqueioAsync(id, ct);
        return NoContent();
    }
}