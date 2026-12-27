using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class SuscripcionBE
    {
        public int SuscripcionId { get; set; }
        public int PagoId { get; set; }
        public int UsuarioId { get; set; }
        public int PlanSuscripcionId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal PrecioContratado { get; set; }
        public string Estado { get; set; }
        public string DVH { get; set; }
        public string NombrePlan { get; set; }   // solo en consultas con JOIN
    }
}
