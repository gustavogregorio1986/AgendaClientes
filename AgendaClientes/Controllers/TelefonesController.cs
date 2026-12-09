using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Service;
using AgendaClientes.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/clientes/{clienteId:int}/telefones")]
[Authorize]
public class TelefonesController : ControllerBase
{
    private readonly ITelefoneService _telefoneService;

    public TelefonesController(ITelefoneService telefoneService)
    {
        _telefoneService = telefoneService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TelefoneDto>>> Listar(int clienteId)
    {
        var telefones = await _telefoneService.ListarPorClienteAsync(clienteId);
        return Ok(telefones.Select(TelefoneService.MapearParaDto).ToList());
    }

    [HttpGet("{telefoneId:int}")]
    public async Task<ActionResult<TelefoneDto>> ObterPorId(int clienteId, int telefoneId)
    {
        var telefone = await _telefoneService.ObterPorIdAsync(telefoneId);
        if (telefone == null || telefone.ClienteId != clienteId)
            return NotFound();

        return Ok(TelefoneService.MapearParaDto(telefone));
    }

    [HttpPost]
    public async Task<ActionResult<TelefoneDto>> Adicionar(int clienteId, [FromBody] TelefoneDto dto)
    {
        var entidade = TelefoneService.MapearParaEntidade(dto);
        var criado = await _telefoneService.AdicionarParaClienteAsync(clienteId, entidade);
        var resposta = TelefoneService.MapearParaDto(criado);

        return CreatedAtAction(nameof(ObterPorId), new { clienteId, telefoneId = resposta.Id }, resposta);
    }

    [HttpPut("{telefoneId:int}")]
    public async Task<IActionResult> Atualizar(int clienteId, int telefoneId, [FromBody] TelefoneDto dto)
    {
        var existente = await _telefoneService.ObterPorIdAsync(telefoneId);
        if (existente == null || existente.ClienteId != clienteId)
            return NotFound();

        var entidade = TelefoneService.MapearParaEntidade(dto);
        var atualizado = await _telefoneService.AtualizarAsync(telefoneId, entidade);
        if (!atualizado)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{telefoneId:int}")]
    public async Task<IActionResult> Excluir(int clienteId, int telefoneId)
    {
        var existente = await _telefoneService.ObterPorIdAsync(telefoneId);
        if (existente == null || existente.ClienteId != clienteId)
            return NotFound();

        var excluido = await _telefoneService.RemoverAsync(telefoneId);
        if (!excluido)
            return NotFound();

        return NoContent();
    }
}