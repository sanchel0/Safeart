using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class PlanDistribucion
    {
        public int EscrowId { get; set; }
        public int ComisionId { get; set; }
        public decimal Reembolso { get; set; }    // al cliente
        public decimal ReembolsoIva { get; set; }    // al cliente
        public decimal Liberacion { get; set; }   // al artista (ya sin comisión)
        public decimal Comision { get; set; }     // a SafeArt
        public string EstadoEscrow { get; set; }  // estado final del Escrow
        public List<int> TransaccionIds { get; set; } = new List<int>();  // se completa al aplicar
    }
}
