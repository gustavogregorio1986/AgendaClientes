using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;

namespace AgendaClientes.Service;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public Task<List<Cliente>> ListarAsync() => _clienteRepository.ObterTodosAsync();

    public Task<Cliente?> ObterPorIdAsync(int id) => _clienteRepository.ObterPorIdAsync(id);

    public async Task<Cliente> CriarAsync(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.NomeCliente))
            throw new ArgumentException("Nome do cliente é obrigatório.");

        // Endereco e ListaTel seguem opcionais na criação
        cliente.ListaTel ??= new List<Telefone>();

        await _clienteRepository.AdicionarAsync(cliente);
        return cliente;
    }

    public async Task<bool> AtualizarAsync(int id, Cliente clienteAtualizado)
    {
        var existente = await _clienteRepository.ObterPorIdAsync(id);
        if (existente == null)
            return false;

        existente.NomeCliente = clienteAtualizado.NomeCliente;
        existente.EmailCliente = clienteAtualizado.EmailCliente;
        existente.Cpf = clienteAtualizado.Cpf;
        existente.Observacao = clienteAtualizado.Observacao;

        existente.ListaTel.Clear();
        foreach (var t in clienteAtualizado.ListaTel ?? new List<Telefone>())
        {
            existente.ListaTel.Add(new Telefone
            {
                Numero = t.Numero,
                Tipo = t.Tipo
            });
        }

        await _clienteRepository.AtualizarAsync(existente);
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var existente = await _clienteRepository.ObterPorIdAsync(id);
        if (existente == null)
            return false;

        await _clienteRepository.RemoverAsync(existente);
        return true;
    }

    public async Task<List<ClienteDto>> ListarDtoAsync()
    {
        var clientes = await ListarAsync();
        return clientes.Select(MapearParaDto).ToList();
    }

    public async Task<ClienteDto?> ObterDtoPorIdAsync(int id)
    {
        var cliente = await ObterPorIdAsync(id);
        return cliente == null ? null : MapearParaDto(cliente);
    }

    public async Task<ClienteDto> CriarDtoAsync(ClienteDto dto)
    {
        var entidade = MapearParaEntidade(dto);
        var criado = await CriarAsync(entidade);
        return MapearParaDto(criado);
    }

    public Task<bool> AtualizarDtoAsync(int id, ClienteDto dto)
    {
        var entidade = MapearParaEntidade(dto);
        return AtualizarAsync(id, entidade);
    }

    public static Cliente MapearParaEntidade(ClienteDto dto) => new()
    {
        Id = dto.Id,
        NomeCliente = dto.NomeCliente,
        EmailCliente = dto.EmailCliente,
        Cpf = dto.Cpf,
        Observacao = dto.Observacao,
        Endereco = dto.Endereco == null
            ? null
            : new Endereco
            {
                Id = dto.Endereco.Id,
                Logradouro = dto.Endereco.Logradouro,
                Numero = dto.Endereco.Numero,
                Cidade = dto.Endereco.Cidade,
                Estado = dto.Endereco.Estado,
                Cep = dto.Endereco.Cep
            },
        ListaTel = (dto.Telefones ?? new List<TelefoneDto>())
            .Select(t => new Telefone
            {
                Id = t.Id,
                Numero = t.Numero,
                Tipo = t.Tipo
            })
            .ToList()
    };

    public static ClienteDto MapearParaDto(Cliente cliente) => new()
    {
        Id = cliente.Id,
        NomeCliente = cliente.NomeCliente,
        EmailCliente = cliente.EmailCliente,
        Cpf = cliente.Cpf,
        Observacao = cliente.Observacao,
        Endereco = cliente.Endereco == null
            ? null
            : new EnderecoDto
            {
                Id = cliente.Endereco.Id,
                Logradouro = cliente.Endereco.Logradouro,
                Numero = cliente.Endereco.Numero,
                Cidade = cliente.Endereco.Cidade,
                Estado = cliente.Endereco.Estado,
                Cep = cliente.Endereco.Cep
            },
        Telefones = (cliente.ListaTel ?? new List<Telefone>())
            .Select(t => new TelefoneDto
            {
                Id = t.Id,
                Numero = t.Numero,
                Tipo = t.Tipo
            })
            .ToList()
    };
}