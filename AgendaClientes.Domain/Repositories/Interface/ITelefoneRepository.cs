using AgendaClientes.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Repositories.Interface
{
    public interface ITelefoneRepository
    {
        Task<Telefone?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Telefone telefone);
        Task AtualizarAsync(Telefone telefone);
        Task RemoverAsync(Telefone telefone);
    }
}
