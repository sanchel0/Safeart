using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ComisionBE
    {
        public int ComisionId { get; set; }
        public decimal Porcentaje { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public bool Activa { get; set; }
        public string DVH { get; set; }
    }
}
