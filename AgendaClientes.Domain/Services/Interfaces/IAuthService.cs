using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Services.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegistrarAsync(string email, string senha);
        Task<bool> LoginAsync(string email, string senha);
        Task LogoutAsync();
    }
}
