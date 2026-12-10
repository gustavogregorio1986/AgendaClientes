using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Repository.Repositories
{
    public class EnderecoRepository : IEnderecoRepository
    {
        private readonly AgendaClientesDbContext _context;

        public EnderecoRepository(AgendaClientesDbContext context)
        {
            _context = context;
        }

        public async Task<Endereco?> ObterPorIdAsync(int id)
        {
            return await _context.Enderecos.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AdicionarAsync(Endereco endereco)
        {
            await _context.Enderecos.AddAsync(endereco);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Endereco>> ObterTodosAsync()
        {
            return await _context.Enderecos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AtualizarAsync(Endereco endereco)
        {
            _context.Enderecos.Update(endereco);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Endereco endereco)
        {
            _context.Enderecos.Remove(endereco);
            await _context.SaveChangesAsync();
        }
    }
}
