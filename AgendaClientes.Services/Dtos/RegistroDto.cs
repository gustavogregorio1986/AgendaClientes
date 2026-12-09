

namespace AgendaClientes.Services.Dtos
{
    public class RegistroDto
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Usuario";
    }
}
