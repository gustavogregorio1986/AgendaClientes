using AgendaClientes.Domain.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Infrastructure.Data;

public class AgendaClientesDbContext : IdentityDbContext<ApplicationUser>
{
    public AgendaClientesDbContext(DbContextOptions<AgendaClientesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();
    public DbSet<Telefone> Telefones => Set<Telefone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // OBRIGATÓRIO: configura as tabelas do Identity (AspNetUsers, AspNetRoles, etc.)
        base.OnModelCreating(modelBuilder);

        // Aplica as suas configurações das entidades de domínio (IEntityTypeConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgendaClientesDbContext).Assembly);
    }
}