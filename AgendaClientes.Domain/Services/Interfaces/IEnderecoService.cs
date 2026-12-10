using AgendaClientes.Domain.Entidades;

namespace AgendaClientes.Domain.Services.Interfaces;

public interface IEnderecoService
{
    Task<Endereco?> ObterPorIdAsync(int id);
    Task<Endereco> SalvarParaClienteAsync(int clienteId, Endereco endereco);
    Task<bool> RemoverAsync(int id);

    Task<IEnumerable<Endereco>> ObterTodosAsync();

    Task<Endereco?> AtualizarAsync(int id, Endereco endereco);
}