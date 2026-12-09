using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Service;
using AgendaClientes.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> Listar()
    {
        var clientes = await _clienteService.ListarAsync();
        return Ok(clientes.Select(ClienteService.MapearParaDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> ObterPorId(int id)
    {
        var cliente = await _clienteService.ObterPorIdAsync(id);
        if (cliente == null)
            return NotFound();

        return Ok(ClienteService.MapearParaDto(cliente));
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Criar([FromBody] ClienteDto dto)
    {
        var entidade = ClienteService.MapearParaEntidade(dto);

        // Garante que apenas o cliente seja gravado neste endpoint
        entidade.Endereco = null;
        entidade.ListaTel?.Clear();

        var criado = await _clienteService.CriarAsync(entidade);
        var resposta = ClienteService.MapearParaDto(criado);

        return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ClienteDto dto)
    {
        var entidade = ClienteService.MapearParaEntidade(dto);
        var atualizado = await _clienteService.AtualizarAsync(id, entidade);
        if (!atualizado)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluido = await _clienteService.ExcluirAsync(id);
        if (!excluido)
            return NotFound();

        return NoContent();
    }
}