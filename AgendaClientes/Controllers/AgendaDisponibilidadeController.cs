using AgendaClientes.Application.Interfaces;
using AgendaClientes.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/agenda-disponibilidade")]
public sealed class AgendaDisponibilidadeController : ControllerBase
{
    private readonly IAgendaDisponibilidadeService _disponibilidadeService;

    public AgendaDisponibilidadeController(IAgendaDisponibilidadeService disponibilidadeService)
    {
        _disponibilidadeService = disponibilidadeService;
    }

    [HttpGet("dias-semana")]
    public async Task<ActionResult<IReadOnlyList<ConfiguracaoAgendaDia>>> ListarDiasSemana(
        CancellationToken ct)
    {
        var itens = await _disponibilidadeService.ListarConfiguracoesAsync(ct);
        return Ok(itens);
    }

    [HttpPut("dias-semana")]
    public async Task<ActionResult<ConfiguracaoAgendaDia>> SalvarDiaSemana(
        [FromBody] ConfiguracaoAgendaDia configuracao,
        CancellationToken ct)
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
    public async Task<ActionResult<IReadOnlyList<BloqueioAgendaData>>> ListarBloqueios(
        CancellationToken ct)
    {
        var itens = await _disponibilidadeService.ListarBloqueiosAsync(ct);
        return Ok(itens);
    }

    [HttpPost("bloqueios")]
    public async Task<ActionResult<BloqueioAgendaData>> CriarBloqueio(
        [FromBody] BloqueioAgendaData bloqueio,
        CancellationToken ct)
    {
        try
        {
            var criado = await _disponibilidadeService.CriarBloqueioAsync(bloqueio, ct);
            return CreatedAtAction(nameof(ListarBloqueios), new { id = criado.Id }, criado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("bloqueios/{id:int}")]
    public async Task<IActionResult> RemoverBloqueio(int id, CancellationToken ct)
    {
        await _disponibilidadeService.RemoverBloqueioAsync(id, ct);
        return NoContent();
    }
}