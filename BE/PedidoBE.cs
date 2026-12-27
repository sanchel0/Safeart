using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class PedidoBE
    {
        public int PedidoId { get; set; }
        public int? PagoId { get; set; }
        public int ServicioId { get; set; }
        public int ClienteId { get; set; }
        public int ArtistaId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; }
        public string Etapa { get; set; }
        public string Estado { get; set; }
        public decimal MontoTotal { get; set; }
        public byte? Calificacion { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string DVH { get; set; }

        // ==========================================
        // PROPIEDADES EXTENDIDAS (Vienen de los JOIN)
        // ==========================================
        public string TituloServicio { get; set; }
        public string CategoriaServicio { get; set; }
        public string ClienteUsername { get; set; }
        public string ArtistaUsername { get; set; }
    }
}
