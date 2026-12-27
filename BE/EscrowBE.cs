using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class EscrowBE
    {
        public int EscrowId { get; set; }
        public int PedidoId { get; set; }
        public int? ComisionId { get; set; }
        public string Estado { get; set; }         // Retenido | Liberado | Reembolsado | Distribuido
        public decimal MontoRetenido { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaLiquidacion { get; set; }
        public string DVH { get; set; }
        // Propiedad adicional (cargada mediante JOIN con la tabla Comision para evitar consultas extras)
        public decimal? PorcentajeComision { get; set; }
    }
}
