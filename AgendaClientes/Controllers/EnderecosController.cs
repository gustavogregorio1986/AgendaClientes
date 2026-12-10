using AgendaClientes.API.DTOs;
using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EnderecosController : ControllerBase
{
    private readonly IEnderecoService _enderecoService;

    public EnderecosController(IEnderecoService enderecoService)
    {
        _enderecoService = enderecoService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct = default)
    {
        var enderecos = await _enderecoService.ObterTodosAsync();
        return Ok(enderecos.Select(MapearParaResposta));
    }

    [HttpGet("cliente/{clienteId:int}")]
    public async Task<IActionResult> ListarPorCliente()
    {
        var enderecos = await _enderecoService.ObterTodosAsync();
        return Ok(enderecos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id, CancellationToken ct = default)
    {
        var endereco = await _enderecoService.ObterPorIdAsync(id);
        if (endereco is null)
            return NotFound();

        return Ok(MapearParaResposta(endereco));
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarEnderecoRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var endereco = new Endereco
            {
                ClienteId = request.ClienteId,
                Cep = request.Cep,
                Numero = request.Numero,
                Complemento = request.Complemento
            };

            var enderecoCriado = await _enderecoService.SalvarParaClienteAsync(request.ClienteId, endereco);

            if (enderecoCriado is null)
                return NotFound("CEP ou cliente não encontrado.");

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = enderecoCriado.Id },
                MapearParaResposta(enderecoCriado));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    private static EnderecoRespostaDto MapearParaResposta(Endereco e) => new()
    {
        Id = e.Id,
        ClienteId = e.ClienteId,
        Cep = e.Cep,
        Logradouro = e.Logradouro,
        Numero = e.Numero,
        Complemento = e.Complemento,
        Bairro = e.Bairro,
        Cidade = e.Cidade,
        Estado = e.Estado
    };
}