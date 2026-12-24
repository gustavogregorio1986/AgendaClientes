using AgendaClientes.Domain.Calendario;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly IAgendamentoRepository _agendamentoService;

    public AgendamentosController(IAgendamentoRepository agendamentoService)
    {
        _agendamentoService = agendamentoService;
    }

    // GET: api/agendamentos?dataInicio=...&dataFim=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Agendamento>>> Listar(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        CancellationToken ct = default)
    {
        var itens = await _agendamentoService.ListarAsync(dataInicio, dataFim, ct);
        return Ok(itens);
    }

    [HttpGet("mes")]
    [ProducesResponseType(typeof(IReadOnlyList<Agendamento>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<Agendamento>>> ObterPorMes(
         [FromQuery] int ano,
         [FromQuery] int mes,
         CancellationToken ct = default)
    {
        try
        {
            var inicio = new DateTime(ano, mes, 1);
            var fim = inicio.AddMonths(1);

            var itens = await _agendamentoService.ObterPorMesAsync(inicio, fim, ct);
            return Ok(itens);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // GET: api/agendamentos/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Agendamento>> ObterPorId(
        int id,
        CancellationToken ct = default)
    {
        var agendamento = await _agendamentoService.ObterPorIdAsync(id, ct);
        if (agendamento is null)
            return NotFound("Agendamento não encontrado.");

        return Ok(agendamento);
    }

    [HttpPost]
    public async Task<ActionResult<Agendamento>> Criar(
        [FromBody] Agendamento agendamento,
        CancellationToken ct)
    {
        try
        {
            var criado = await _agendamentoService.CriarAsync(agendamento, ct);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    // PATCH: api/agendamentos/5/cancelar
    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(
    int id,
    [FromQuery] string? motivo = null,
    CancellationToken ct = default)
    {
        try
        {
            var usuarioResponsavel = User?.Identity?.Name ?? "sistema";

            var cancelado = await _agendamentoService.CancelarAsync(
                id,
                usuarioResponsavel,
                motivo,
                ct);

            if (!cancelado)
                return NotFound(new { mensagem = "Agendamento não encontrado." });

            return Ok(new { mensagem = "Agendamento cancelado com sucesso." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    // PUT: api/agendamentos/5
    // PUT: api/agendamentos/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Agendamento>> Atualizar(
        int id,
        [FromBody] Agendamento agendamento,
        CancellationToken ct = default)
    {
        try
        {
            var usuarioResponsavel = User?.Identity?.Name ?? "sistema";

            var atualizado = await _agendamentoService.AtualizarAsync(
                id,
                agendamento,
                usuarioResponsavel,
                ct);

            if (atualizado is null)
                return NotFound("Agendamento não encontrado.");

            return Ok(atualizado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // DELETE: api/agendamentos/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(
        int id,
        CancellationToken ct = default)
    {
        var removido = await _agendamentoService.ExcluirAsync(id, ct);
        if (!removido)
            return NotFound("Agendamento não encontrado.");

        return NoContent();
    }

    [HttpGet("visao")]
    public async Task<ActionResult<IReadOnlyList<Agendamento>>> ObterVisao(
    [FromQuery] string modo = "dia",
    [FromQuery] DateOnly? data = null,
    [FromQuery] string? busca = null,
    CancellationToken cancellationToken = default)
    {
        var dataBase = data ?? DateOnly.FromDateTime(DateTime.Today);
        var modoNormalizado = modo?.Trim().ToLowerInvariant() == "semana" ? "semana" : "dia";

        DateTime inicioPeriodo;
        DateTime fimPeriodo;

        if (modoNormalizado == "semana")
        {
            int diasDesdeSegunda = ((int)dataBase.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            var inicioSemana = dataBase.AddDays(-diasDesdeSegunda);
            inicioPeriodo = inicioSemana.ToDateTime(TimeOnly.MinValue);
            fimPeriodo = inicioSemana.AddDays(7).ToDateTime(TimeOnly.MinValue);
        }
        else
        {
            inicioPeriodo = dataBase.ToDateTime(TimeOnly.MinValue);
            fimPeriodo = dataBase.AddDays(1).ToDateTime(TimeOnly.MinValue);
        }

        var resultado = await _agendamentoService.ObterItensVisaoAsync(
            inicioPeriodo,
            fimPeriodo,
            busca,
            cancellationToken);

        return Ok(resultado);
    }
}