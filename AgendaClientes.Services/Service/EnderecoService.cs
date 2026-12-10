using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;
using AgendaClientes.Services.Service;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace AgendaClientes.Service;

public class EnderecoService : IEnderecoService
{
    private readonly IEnderecoRepository _enderecoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly HttpClient _httpClient;

    public EnderecoService(
        IEnderecoRepository enderecoRepository,
        IClienteRepository clienteRepository,
        HttpClient httpClient)
    {
        _enderecoRepository = enderecoRepository;
        _clienteRepository = clienteRepository;
        _httpClient = httpClient;
    }

    public Task<Endereco?> ObterPorIdAsync(int id) => _enderecoRepository.ObterPorIdAsync(id);

    public async Task<Endereco> SalvarParaClienteAsync(int clienteId, Endereco endereco)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        var dadosCep = await BuscarCepAsync(endereco.Cep)
            ?? throw new ArgumentException("CEP inválido ou não encontrado.");

        var cepLimpo = Regex.Replace(endereco.Cep, @"\D", "");
        var logradouro = dadosCep.Logradouro ?? string.Empty;
        var bairro = dadosCep.Bairro ?? string.Empty;
        var cidade = dadosCep.Localidade ?? string.Empty;
        var estado = dadosCep.Uf ?? string.Empty;

        endereco.ClienteId = clienteId;
        endereco.Cep = cepLimpo;
        endereco.Logradouro = logradouro;
        endereco.Bairro = bairro;
        endereco.Cidade = cidade;
        endereco.Estado = estado;

        if (cliente.Endereco == null)
        {
            cliente.Endereco = endereco;
            await _clienteRepository.AtualizarAsync(cliente);
            return cliente.Endereco;
        }

        cliente.Endereco.Logradouro = logradouro;
        cliente.Endereco.Bairro = bairro;
        cliente.Endereco.Numero = endereco.Numero;
        cliente.Endereco.Complemento = endereco.Complemento;
        cliente.Endereco.Cidade = cidade;
        cliente.Endereco.Estado = estado;
        cliente.Endereco.Cep = cepLimpo;

        await _enderecoRepository.AtualizarAsync(cliente.Endereco);
        return cliente.Endereco;
    }

    public async Task<Endereco?> AtualizarAsync(int id, Endereco endereco)
    {
        var enderecoExistente = await _enderecoRepository.ObterPorIdAsync(id);
        if (enderecoExistente is null)
            return null;

        var dadosCep = await BuscarCepAsync(endereco.Cep)
            ?? throw new ArgumentException("CEP inválido ou não encontrado.");

        var cepLimpo = Regex.Replace(endereco.Cep, @"\D", "");

        enderecoExistente.Cep = cepLimpo;
        enderecoExistente.Logradouro = dadosCep.Logradouro ?? string.Empty;
        enderecoExistente.Numero = endereco.Numero;
        enderecoExistente.Complemento = endereco.Complemento;
        enderecoExistente.Bairro = dadosCep.Bairro ?? string.Empty;
        enderecoExistente.Cidade = dadosCep.Localidade ?? string.Empty;
        enderecoExistente.Estado = dadosCep.Uf ?? string.Empty;

        await _enderecoRepository.AtualizarAsync(enderecoExistente);
        return enderecoExistente;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var endereco = await _enderecoRepository.ObterPorIdAsync(id);
        if (endereco == null)
            return false;

        await _enderecoRepository.RemoverAsync(endereco);
        return true;
    }

    public async Task<IEnumerable<Endereco>> ObterTodosAsync()
    {
        return await _enderecoRepository.ObterTodosAsync();
    }

    private async Task<ViaCepResponse?> BuscarCepAsync(string? cep)
    {
        var cepLimpo = Regex.Replace(cep ?? string.Empty, @"\D", "");
        if (cepLimpo.Length != 8)
            return null;

        var resposta = await _httpClient.GetFromJsonAsync<ViaCepResponse>(
            $"https://viacep.com.br/ws/{cepLimpo}/json/");

        if (resposta is null || resposta.Erro == true)
            return null;

        return resposta;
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