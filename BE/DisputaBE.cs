using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class DisputaBE
    {
        public int DisputaId { get; set; }
        public int PedidoId { get; set; }
        public int UsuarioId { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaApertura { get; set; }
        public string Resolucion { get; set; }
        public decimal? PorcentajeCliente { get; set; }
        public int? AdministradorId { get; set; }
        public DateTime? FechaResolucion { get; set; }
        public string DVH { get; set; }
        public string AbiertaPorUsername { get; set; }
        public string AdministradorUsername { get; set; }

        public bool Resuelta { get { return Resolucion != null; } }
        public string TituloServicio { get; set; }
        public string ClienteUsername { get; set; }
        public string ArtistaUsername { get; set; }
        public decimal MontoTotal { get; set; }
    }
}
