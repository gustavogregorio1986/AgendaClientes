using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AgendaClientes.Service;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IdentityResult> RegistrarAsync(string email, string senha)
    {
        var usuario = new ApplicationUser
        {
            UserName = email,
            Email = email
        };

        return await _userManager.CreateAsync(usuario, senha);
    }

    public async Task<bool> LoginAsync(string email, string senha)
    {
        var resultado = await _signInManager.PasswordSignInAsync(
            userName: email,
            password: senha,
            isPersistent: false,
            lockoutOnFailure: false
        );

        return resultado.Succeeded;
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }
}