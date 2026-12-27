using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class DatosFiscalesBE
    {
        public int UsuarioId { get; set; }
        public string CuitCuil { get; set; }
        public string CondicionIVA { get; set; }
        public string RazonSocial { get; set; }
        public string CbuAlias { get; set; }   // Solo artistas
    }
}
