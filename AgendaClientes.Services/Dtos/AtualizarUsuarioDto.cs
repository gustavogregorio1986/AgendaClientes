using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Services.Dtos
{
    public class AtualizarUsuarioDto
    {
        public string Email { get; set; } = string.Empty;
        public string Perfil { get; set; } = "Usuario";
    }
}
