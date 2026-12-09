using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace AgendaClientes.Repository.Repositories
{
    public class TelefoneRepository : ITelefoneRepository
    {
        private readonly AgendaClientesDbContext _context;

        public TelefoneRepository(AgendaClientesDbContext context)
        {
            _context = context;
        }

        public async Task<Telefone?> ObterPorIdAsync(int id)
        {
            return await _context.Telefones.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task AdicionarAsync(Telefone telefone)
        {
            await _context.Telefones.AddAsync(telefone);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Telefone telefone)
        {
            _context.Telefones.Update(telefone);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Telefone telefone)
        {
            _context.Telefones.Remove(telefone);
            await _context.SaveChangesAsync();
        }
    }
}
