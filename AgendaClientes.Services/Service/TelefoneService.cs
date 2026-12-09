using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;

namespace AgendaClientes.Service;

public class TelefoneService : ITelefoneService
{
    private readonly ITelefoneRepository _telefoneRepository;
    private readonly IClienteRepository _clienteRepository;

    public TelefoneService(ITelefoneRepository telefoneRepository, IClienteRepository clienteRepository)
    {
        _telefoneRepository = telefoneRepository;
        _clienteRepository = clienteRepository;
    }

    public async Task<List<Telefone>> ListarPorClienteAsync(int clienteId)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId);
        return cliente?.ListaTel?.ToList() ?? new List<Telefone>();
    }

    public Task<Telefone?> ObterPorIdAsync(int id) => _telefoneRepository.ObterPorIdAsync(id);

    public async Task<Telefone> AdicionarParaClienteAsync(int clienteId, Telefone telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone.Numero))
            throw new ArgumentException("Número de telefone é obrigatório.");

        var cliente = await _clienteRepository.ObterPorIdAsync(clienteId)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");

        cliente.ListaTel ??= new List<Telefone>();
        cliente.ListaTel.Add(telefone);

        await _clienteRepository.AtualizarAsync(cliente);
        return telefone;
    }

    public async Task<bool> AtualizarAsync(int id, Telefone telefoneAtualizado)
    {
        var telefone = await _telefoneRepository.ObterPorIdAsync(id);
        if (telefone == null)
            return false;

        telefone.Numero = telefoneAtualizado.Numero;
        telefone.Tipo = telefoneAtualizado.Tipo;

        await _telefoneRepository.AtualizarAsync(telefone);
        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var telefone = await _telefoneRepository.ObterPorIdAsync(id);
        if (telefone == null)
            return false;

        await _telefoneRepository.RemoverAsync(telefone);
        return true;
    }

    public static Telefone MapearParaEntidade(TelefoneDto dto) => new()
    {
        Id = dto.Id,
        Numero = dto.Numero,
        Tipo = dto.Tipo
    };

    public static TelefoneDto MapearParaDto(Telefone telefone) => new()
    {
        Id = telefone.Id,
        Numero = telefone.Numero,
        Tipo = telefone.Tipo
    };
}