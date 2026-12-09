using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Services.Interfaces;
using AgendaClientes.Services.Dtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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

    // CREATE - Cadastra novo usuário escolhendo "Admin" ou "Usuario"
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistroDto dto)
    {
        var resultado = await _authService.RegistrarAsync(dto.Email, dto.Senha);
        if (!resultado.Succeeded)
            return BadRequest(resultado.Errors.Select(e => e.Description));

        var usuarioCriado = await _userManager.FindByEmailAsync(dto.Email);
        if (usuarioCriado != null)
        {
            var perfilEscolhido = NormalizarPerfil(dto.Perfil);
            await GarantirRoleEAtribuirAsync(usuarioCriado, perfilEscolhido);
        }

        return Ok(new { mensagem = "Usuário cadastrado com sucesso." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
            return BadRequest(new { mensagem = "E-mail e senha são obrigatórios." });

        var emailNormalizado = dto.Email.Trim();
        var usuario = await _userManager.FindByEmailAsync(emailNormalizado);
        if (usuario == null)
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        // 1. Verifica bloqueio da conta (se lockout estiver ativo no Identity) e a senha
        if (await _userManager.IsLockedOutAsync(usuario))
            return Unauthorized(new { mensagem = "Conta temporariamente bloqueada por excesso de tentativas." });

        var senhaValida = await _userManager.CheckPasswordAsync(usuario, dto.Senha);
        if (!senhaValida)
        {
            await _userManager.AccessFailedAsync(usuario);
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }

        await _userManager.ResetAccessFailedCountAsync(usuario);

        // 2. Só permite o login se o usuário estiver ATIVO
        if (!usuario.Ativo)
            return Unauthorized(new { mensagem = "Usuário inativo. Procure o administrador para ativar sua conta." });

        // 3. Monta as claims (incluindo roles) e emite o cookie de autenticação do Identity
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, usuario.Id),
        new Claim(ClaimTypes.Name, usuario.UserName ?? usuario.Email ?? string.Empty),
        new Claim(ClaimTypes.Email, usuario.Email ?? string.Empty)
    };

        var roles = await _userManager.GetRolesAsync(usuario);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var claimsExtras = await _userManager.GetClaimsAsync(usuario);
        claims.AddRange(claimsExtras);

        var identity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            IdentityConstants.ApplicationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false });

        return Ok(new { mensagem = "Login realizado com sucesso." });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return Ok(new { mensagem = "Logout realizado com sucesso." });
    }

    // READ - Retorna o usuário logado e seu perfil ("Admin" ou "Usuario")
    [Authorize]
    [HttpGet("UsuarioLogado")]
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

    [Authorize(Roles = "Admin")]
    [HttpPatch("usuarios/{id}/status")]
    public async Task<ActionResult<UsuarioResumoDto>> DefinirStatusUsuario(string id, [FromQuery] bool ativo)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            return NotFound();

        var usuarioAtual = await _userManager.GetUserAsync(User);
        if (usuarioAtual != null && usuarioAtual.Id == usuario.Id && !ativo)
            return BadRequest(new { mensagem = "Você não pode deixar o próprio usuário logado como não ativo." });

        usuario.Ativo = ativo;

        var updateResult = await _userManager.UpdateAsync(usuario);
        if (!updateResult.Succeeded)
            return BadRequest(updateResult.Errors.Select(e => e.Description));

        var roles = await _userManager.GetRolesAsync(usuario);
        return Ok(new UsuarioResumoDto
        {
            Id = usuario.Id,
            Email = usuario.Email ?? string.Empty,
            UserName = usuario.UserName ?? string.Empty,
            Perfil = roles.Contains("Admin") ? "Admin" : "Usuario",
            Ativo = usuario.Ativo
        });
    }

    // READ - Lista todos os usuários para escolher no front-end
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

    // READ - Busca um usuário específico pelo ID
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

    // UPDATE - Atualiza e-mail/username e o perfil ("Admin" ou "Usuario")
    [Authorize(Roles = "Admin")]
    [HttpPut("usuarios/{id}")]
    public async Task<IActionResult> AtualizarUsuario(string id, [FromBody] AtualizarUsuarioDto dto)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            return NotFound();

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var setEmailResult = await _userManager.SetEmailAsync(usuario, dto.Email);
            if (!setEmailResult.Succeeded)
                return BadRequest(setEmailResult.Errors.Select(e => e.Description));

            var setUserNameResult = await _userManager.SetUserNameAsync(usuario, dto.Email);
            if (!setUserNameResult.Succeeded)
                return BadRequest(setUserNameResult.Errors.Select(e => e.Description));
        }

        var rolesAtuais = await _userManager.GetRolesAsync(usuario);
        if (rolesAtuais.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(usuario, rolesAtuais);
            if (!removeResult.Succeeded)
                return BadRequest(removeResult.Errors.Select(e => e.Description));
        }

        var novoPerfil = NormalizarPerfil(dto.Perfil);
        await GarantirRoleEAtribuirAsync(usuario, novoPerfil);

        return NoContent();
    }

    // DELETE - Exclui um usuário pelo ID
    [Authorize(Roles = "Admin")]
    [HttpDelete("usuarios/{id}")]
    public async Task<IActionResult> ExcluirUsuario(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario == null)
            return NotFound();

        var usuarioAtual = await _userManager.GetUserAsync(User);
        if (usuarioAtual != null && usuarioAtual.Id == usuario.Id)
            return BadRequest(new { mensagem = "Você não pode excluir o próprio usuário logado." });

        var resultado = await _userManager.DeleteAsync(usuario);
        if (!resultado.Succeeded)
            return BadRequest(resultado.Errors.Select(e => e.Description));

        return NoContent();
    }

    private static string NormalizarPerfil(string? perfil)
    {
        return string.Equals(perfil, "Admin", StringComparison.OrdinalIgnoreCase)
            ? "Admin"
            : "Usuario";
    }

    private async Task GarantirRoleEAtribuirAsync(ApplicationUser usuario, string perfil)
    {
        if (!await _roleManager.RoleExistsAsync(perfil))
        {
            await _roleManager.CreateAsync(new IdentityRole(perfil));
        }

        if (!await _userManager.IsInRoleAsync(usuario, perfil))
        {
            await _userManager.AddToRoleAsync(usuario, perfil);
        }
    }
}