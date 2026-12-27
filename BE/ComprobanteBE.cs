using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ComprobanteBE
    {
        public TipoComprobante Tipo { get; set; }
        public string Numero { get; set; }            // PAG-00014 / LIQ-00003 / REM-00002
        public string Titulo { get; set; }
        public DateTime Fecha { get; set; }

        public int UsuarioDuenioId { get; set; }      // quien puede descargarlo
        public string EtiquetaParte { get; set; }     // Titular / Beneficiario (Artista) / Beneficiario (Cliente)
        public string Parte { get; set; }

        public string EtiquetaConcepto { get; set; }  // Servicio / Plan
        public string Concepto { get; set; }
        public int? PedidoId { get; set; }
        public int? EscrowId { get; set; }

        public string MedioPago { get; set; }
        public string Estado { get; set; }
        public string Detalle { get; set; }

        public decimal Monto { get; set; }            // total / neto / reembolsado
        public decimal? MontoBruto { get; set; }      // liquidación
        public decimal? Comision { get; set; }        // liquidación
        public decimal? Porcentaje { get; set; }      // liquidación

        public string CuitCuil { get; set; }          // de la parte (cliente o artista), si tiene datos fiscales
        public string CbuAlias { get; set; }          // liquidación: destino de la acreditación
        public int? PagoOrigenId { get; set; }        // reembolso: pago original
        public string TipoReembolso { get; set; }     // "Total" | "Parcial"
    }
}
