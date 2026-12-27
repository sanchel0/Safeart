using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class FacturaBE
    {
        public int FacturaId { get; set; }
        public int PagoId { get; set; }
        public int UsuarioId { get; set; }
        public int? PedidoId { get; set; }
        public int? SuscripcionId { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }            // A | B
        public string PuntoVenta { get; set; }
        public int Numero { get; set; }
        public string Detalle { get; set; }
        public decimal AlicuotaIva { get; set; }
        public decimal Neto { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public string RazonSocial { get; set; }
        public string CuitCuil { get; set; }
        public string CondicionIVA { get; set; }
        public string Cae { get; set; }
        public string DVH { get; set; }

        public string NumeroCompleto => PuntoVenta + "-" + Numero.ToString("00000000");
    }

    // Lo que se le muestra al cliente antes de pagar
    public class ResumenCobroBE
    {
        public decimal Neto { get; set; }
        public decimal AlicuotaIva { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
    }
}
