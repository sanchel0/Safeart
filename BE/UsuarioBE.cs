using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class UsuarioBE
    {
        public UsuarioBE(string username) { Username = username; }
        public UsuarioBE()
        {
            Bloqueo = false;
            Activo = true;
        }
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public Language Idioma { get; set; }
        public PermisoCompuesto Rol { get; set; }
        public bool Bloqueo { get; set; }
        public bool Activo { get; set; }
        public int Intentos { get; set; }
        public string NombreRol => Rol?.Nombre ?? "";
    }
}
