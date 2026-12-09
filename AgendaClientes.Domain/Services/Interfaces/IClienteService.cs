using AgendaClientes.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Services.Interfaces
{
    public interface IClienteService
    {
        Task<List<Cliente>> ListarAsync();
        Task<Cliente?> ObterPorIdAsync(int id);
        Task<Cliente> CriarAsync(Cliente cliente);
        Task<bool> AtualizarAsync(int id, Cliente cliente);
        Task<bool> ExcluirAsync(int id);
    }
}
