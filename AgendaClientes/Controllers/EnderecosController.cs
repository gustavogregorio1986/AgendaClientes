using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Service;
using AgendaClientes.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/clientes/{clienteId:int}/endereco")]
[Authorize]
public class EnderecosController : ControllerBase
{
    private readonly IEnderecoService _enderecoService;

    public EnderecosController(IEnderecoService enderecoService)
    {
        _enderecoService = enderecoService;
    }

    [HttpGet]
    public async Task<ActionResult<EnderecoDto>> Obter(int clienteId)
    {
        var endereco = await _enderecoService.ObterPorIdAsync(clienteId);
        if (endereco == null)
            return NotFound();

        return Ok(EnderecoService.MapearParaDto(endereco));
    }

    [HttpPut]
    public async Task<ActionResult<EnderecoDto>> Salvar(int clienteId, [FromBody] EnderecoDto dto)
    {
        var entidade = EnderecoService.MapearParaEntidade(dto);
        var salvo = await _enderecoService.SalvarParaClienteAsync(clienteId, entidade);
        return Ok(EnderecoService.MapearParaDto(salvo));
    }

    [HttpDelete]
    public async Task<IActionResult> Remover(int clienteId)
    {
        var removido = await _enderecoService.RemoverAsync(clienteId);
        if (!removido)
            return NotFound();

        return NoContent();
    }
}