using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ResumenSuscripcion
    {
        public bool Vigente { get; set; }
        public int? PlanSuscripcionId { get; set; }
        public string NombrePlan { get; set; }
        public DateTime? Vence { get; set; }      // último vencimiento (incluye renovaciones anticipadas)
        public int DiasRestantes { get; set; }
    }
}
