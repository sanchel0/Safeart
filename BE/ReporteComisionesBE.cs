using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ReporteComisionesBE
    {
        public List<PuntoEvolucionBE> Puntos { get; set; } = new List<PuntoEvolucionBE>();
        public string Granularidad { get; set; }          // Diaria | Mensual
        public decimal TotalComisiones { get; set; }
        public decimal TotalTransaccionado { get; set; }
        public decimal FondosEscrow { get; set; }
    }
}
