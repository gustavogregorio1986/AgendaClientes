using Microsoft.AspNetCore.Identity;

namespace AgendaClientes.Domain.Entidades;

public class ApplicationUser : IdentityUser
{
    public string NomeCompleto { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
}