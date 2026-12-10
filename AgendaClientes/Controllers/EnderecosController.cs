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

            var resposta = new EnderecoRespostaDto
            {
                Id = enderecoCriado.Id,
                ClienteId = enderecoCriado.ClienteId,
                Cep = enderecoCriado.Cep,
                Logradouro = enderecoCriado.Logradouro,
                Numero = enderecoCriado.Numero,
                Complemento = enderecoCriado.Complemento,
                Bairro = enderecoCriado.Bairro,
                Cidade = enderecoCriado.Cidade,
                Estado = enderecoCriado.Estado
            };

            return CreatedAtAction(nameof(ObterPorId), new { id = enderecoCriado.Id }, resposta);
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

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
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

        var resposta = new EnderecoRespostaDto
        {
            Id = endereco.Id,
            ClienteId = endereco.ClienteId,
            Cep = endereco.Cep,
            Logradouro = endereco.Logradouro,
            Numero = endereco.Numero,
            Complemento = endereco.Complemento,
            Bairro = endereco.Bairro,
            Cidade = endereco.Cidade,
            Estado = endereco.Estado
        };

        return Ok(resposta);
    }
}