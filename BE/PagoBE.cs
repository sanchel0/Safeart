using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class PagoBE
    {
        public int PagoId { get; set; }
        public int UsuarioId { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }        // Aprobado | Rechazado
        public string MedioPago { get; set; }
        public string DVH { get; set; }

        public string Username { get; set; }
    }
}
