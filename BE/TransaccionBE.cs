using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class TransaccionBE
    {
        public int TransaccionId { get; set; }
        public int EscrowId { get; set; }
        public string Tipo { get; set; }           // Liberacion | Reembolso | Comision
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string DVH { get; set; }
    }
}
