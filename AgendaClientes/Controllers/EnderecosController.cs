using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Service;
using AgendaClientes.Services.Dtos;
using AgendaClientes.Services.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/clientes/{clienteId:int}/endereco")]
[Authorize]
public class EnderecosController : ControllerBase
{
    private readonly IEnderecoService _enderecoService;
    private readonly ViaCepService _viaCepService;

    public EnderecosController(IEnderecoService enderecoService, ViaCepService viaCepService)
    {
        _enderecoService = enderecoService;
        _viaCepService = viaCepService;
    }

    [HttpGet]
    public async Task<ActionResult<EnderecoDto>> Obter(int clienteId)
    {
        if (clienteId <= 0)
            return BadRequest(new { mensagem = "ID do cliente inválido." });

        var endereco = await _enderecoService.ObterPorIdAsync(clienteId);
        if (endereco == null)
            return NotFound(new { mensagem = "Endereço não encontrado para este cliente." });

        return Ok(EnderecoService.MapearParaDto(endereco));
    }

    [HttpPut]
    public async Task<ActionResult<EnderecoDto>> Salvar(int clienteId, [FromBody] EnderecoDto dto)
    {
        if (clienteId <= 0)
            return BadRequest(new { mensagem = "ID do cliente inválido." });

        if (dto == null)
            return BadRequest(new { mensagem = "Dados do endereço são obrigatórios." });

        if (!string.IsNullOrWhiteSpace(dto.Cep))
        {
            var cepInfo = await _viaCepService.BuscarPorCepAsync(dto.Cep);
            if (cepInfo == null)
                return BadRequest(new { mensagem = "CEP inválido ou não encontrado." });

            dto.Logradouro = string.IsNullOrWhiteSpace(dto.Logradouro) ? cepInfo.Logradouro : dto.Logradouro;
            dto.Bairro = string.IsNullOrWhiteSpace(dto.Bairro) ? cepInfo.Bairro : dto.Bairro;
            dto.Cidade = string.IsNullOrWhiteSpace(dto.Cidade) ? cepInfo.Localidade : dto.Cidade;
            dto.Estado = string.IsNullOrWhiteSpace(dto.Estado) ? cepInfo.Uf : dto.Estado;
            if (string.IsNullOrWhiteSpace(dto.Complemento))
                dto.Complemento = cepInfo.Complemento;
        }

        var entidade = EnderecoService.MapearParaEntidade(dto);
        var salvo = await _enderecoService.SalvarParaClienteAsync(clienteId, entidade);

        if (salvo == null)
            return NotFound(new { mensagem = "Cliente não encontrado para associar o endereço." });

        return Ok(EnderecoService.MapearParaDto(salvo));
    }

    [HttpGet("cep/{cep}")]
    public async Task<IActionResult> BuscarPorCep(string cep)
    {
        if (string.IsNullOrWhiteSpace(cep))
            return BadRequest(new { mensagem = "CEP é obrigatório." });

        var endereco = await _viaCepService.BuscarPorCepAsync(cep);
        if (endereco == null)
            return NotFound(new { mensagem = "CEP inválido ou não encontrado." });

        return Ok(new
        {
            cep = endereco.Cep,
            logradouro = endereco.Logradouro,
            complemento = endereco.Complemento,
            bairro = endereco.Bairro,
            cidade = endereco.Localidade,
            estado = endereco.Uf
        });
    }

    [HttpDelete]
    public async Task<IActionResult> Remover(int clienteId)
    {
        if (clienteId <= 0)
            return BadRequest(new { mensagem = "ID do cliente inválido." });

        var removido = await _enderecoService.RemoverAsync(clienteId);
        if (!removido)
            return NotFound(new { mensagem = "Endereço não encontrado para remoção." });

        return NoContent();
    }
}