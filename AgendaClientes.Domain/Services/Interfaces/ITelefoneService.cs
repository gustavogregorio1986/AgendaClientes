using AgendaClientes.Domain.Entidades;

namespace AgendaClientes.Domain.Services.Interfaces;

public interface ITelefoneService
{
    Task<List<Telefone>> ListarPorClienteAsync(int clienteId);
    Task<Telefone?> ObterPorIdAsync(int id);
    Task<Telefone> AdicionarParaClienteAsync(int clienteId, Telefone telefone);
    Task<bool> AtualizarAsync(int id, Telefone telefone);
    Task<bool> RemoverAsync(int id);
}