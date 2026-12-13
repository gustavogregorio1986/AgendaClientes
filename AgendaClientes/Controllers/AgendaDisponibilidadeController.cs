using System;
using System.Collections.Generic;
using System.Linq;
using AgendaClientes.Application.Interfaces;
using AgendaClientes.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/agenda-disponibilidade")]
public sealed class AgendaDisponibilidadeController : ControllerBase
{
    private readonly IAgendaDisponibilidadeService _disponibilidadeService;

    public AgendaDisponibilidadeController(IAgendaDisponibilidadeService disponibilidadeService)
    {
        _disponibilidadeService = disponibilidadeService;
    }

    [HttpGet("slots")]
    public async Task<IActionResult> ObterSlots(
        [FromQuery] DateTime data,
        [FromQuery] int duracaoMinutos = 30,
        [FromQuery] int passoMinutos = 30,
        CancellationToken ct = default)
    {
        try
        {
            var dataOnly = DateOnly.FromDateTime(data);
            var slots = await _disponibilidadeService.ObterHorariosDisponiveisAsync(
                dataOnly,
                duracaoMinutos,
                passoMinutos,
                ct);

            var resposta = slots.Select(s => new
            {
                s.HoraInicio,
                s.HoraFim
            });

            return Ok(resposta);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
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