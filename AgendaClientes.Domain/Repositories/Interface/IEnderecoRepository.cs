using AgendaClientes.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Repositories.Interface
{
    public interface IEnderecoRepository
    {
        Task<Endereco?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Endereco endereco);
        Task AtualizarAsync(Endereco endereco);
        Task RemoverAsync(Endereco endereco);
        Task<IEnumerable<Endereco>> ObterTodosAsync();
    }
}
