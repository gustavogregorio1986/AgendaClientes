using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Repository;

public class ClienteRepository : IClienteRepository
{
    private readonly AgendaClientesDbContext _context;

    public ClienteRepository(AgendaClientesDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ObterTodosAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .Include(c => c.Endereco)
            .Include(c => c.ListaTel)
            .ToListAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        return await _context.Clientes
            .Include(c => c.Endereco)
            .Include(c => c.ListaTel)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AdicionarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}

