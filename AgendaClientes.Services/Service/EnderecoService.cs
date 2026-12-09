using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;

namespace AgendaClientes.Service;

public class EnderecoService : IEnderecoService
{
    private readonly IEnderecoRepository _enderecoRepository;
    private readonly IClienteRepository _clienteRepository;

    public EnderecoService(IEnderecoRepository enderecoRepository, IClienteRepository clienteRepository)
    {
        _enderecoRepository = enderecoRepository;
        _clienteRepository = clienteRepository;
    }

    public Task<Endereco?> ObterPorIdAsync(int id) => _enderecoRepository.ObterPorIdAsync(id);

    public async Task<Endereco> SalvarParaClienteAsync(int clienteId, Endereco endereco)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        if (cliente.Endereco == null)
        {
            cliente.Endereco = endereco;
            await _clienteRepository.AtualizarAsync(cliente);
            return cliente.Endereco;
        }

        cliente.Endereco.Logradouro = endereco.Logradouro;
        cliente.Endereco.Numero = endereco.Numero;
        cliente.Endereco.Cidade = endereco.Cidade;
        cliente.Endereco.Estado = endereco.Estado;
        cliente.Endereco.Cep = endereco.Cep;

        await _enderecoRepository.AtualizarAsync(cliente.Endereco);
        return cliente.Endereco;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var endereco = await _enderecoRepository.ObterPorIdAsync(id);
        if (endereco == null)
            return false;

        await _enderecoRepository.RemoverAsync(endereco);
        return true;
    }

    public static Endereco MapearParaEntidade(EnderecoDto dto) => new()
    {
        Id = dto.Id,
        Logradouro = dto.Logradouro,
        Numero = dto.Numero,
        Cidade = dto.Cidade,
        Estado = dto.Estado,
        Cep = dto.Cep
    };

    public static EnderecoDto MapearParaDto(Endereco endereco) => new()
    {
        Id = endereco.Id,
        Logradouro = endereco.Logradouro,
        Numero = endereco.Numero,
        Cidade = endereco.Cidade,
        Estado = endereco.Estado,
        Cep = endereco.Cep
    };
}