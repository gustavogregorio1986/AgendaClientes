using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AuthController(
        IAuthService authService,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _authService = authService;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistroDto dto)
    {
        var resultado = await _authService.RegistrarAsync(dto.Email, dto.Senha);
        if (!resultado.Succeeded)
            return BadRequest(resultado.Errors.Select(e => e.Description));

        var usuarioCriado = await _userManager.FindByEmailAsync(dto.Email);
        if (usuarioCriado != null)
        {
            var perfilEscolhido = string.Equals(dto.Perfil, "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin"
                : "Usuario";

            if (!await _roleManager.RoleExistsAsync(perfilEscolhido))
            {
                await _roleManager.CreateAsync(new IdentityRole(perfilEscolhido));
            }

            if (!await _userManager.IsInRoleAsync(usuarioCriado, perfilEscolhido))
            {
                await _userManager.AddToRoleAsync(usuarioCriado, perfilEscolhido);
            }
        }

        return Ok(new { mensagem = "Usuário cadastrado com sucesso." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var autenticado = await _authService.LoginAsync(dto.Email, dto.Senha);
        if (!autenticado)
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        return Ok(new { mensagem = "Login realizado com sucesso." });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return Ok(new { mensagem = "Logout realizado com sucesso." });
    }

    // Retorna o usuário logado e se ele é Admin ou Usuario
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioResumoDto>> UsuarioLogado()
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario == null)
            return Unauthorized();

        var roles = await _userManager.GetRolesAsync(usuario);
        return Ok(new UsuarioResumoDto
        {
            Id = usuario.Id,
            Email = usuario.Email ?? string.Empty,
            UserName = usuario.UserName ?? string.Empty,
            Perfil = roles.Contains("Admin") ? "Admin" : "Usuario"
        });
    }

    // Lista os usuários para escolher no front-end (ex.: num <select>)
    [Authorize]
    [HttpGet("usuarios")]
    public async Task<ActionResult<List<UsuarioResumoDto>>> ListarUsuarios()
    {
        var usuarios = await _userManager.Users.ToListAsync();
        var lista = new List<UsuarioResumoDto>();

        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            lista.Add(new UsuarioResumoDto
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                UserName = u.UserName ?? string.Empty,
                Perfil = roles.Contains("Admin") ? "Admin" : "Usuario"
            });
        }

        return Ok(lista);
    }

    // Busca um usuário específico após a escolha pelo id
    [Authorize]
    [HttpGet("usuarios/{id}")]
    public async Task<ActionResult<UsuarioResumoDto>> ObterUsuarioPorId(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(usuario);
        return Ok(new UsuarioResumoDto
        {
            Id = usuario.Id,
            Email = usuario.Email ?? string.Empty,
            UserName = usuario.UserName ?? string.Empty,
            Perfil = roles.Contains("Admin") ? "Admin" : "Usuario"
        });
    }
}