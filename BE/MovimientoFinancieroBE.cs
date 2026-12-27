using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Fila de las grillas de MisFinanzas. Monto con signo: negativo = salió, positivo = entró.
    public class MovimientoFinancieroBE
    {
        public DateTime Fecha { get; set; }
        public TipoMovimientoFinanciero Tipo { get; set; }
        public int? PedidoId { get; set; }
        public string Concepto { get; set; }          // servicio o plan
        public string MedioPago { get; set; }
        public decimal Monto { get; set; }
        public decimal? MontoBruto { get; set; }      // artista: antes de comisión
        public decimal? Comision { get; set; }        // artista
        public DateTime? VigenteDesde { get; set; }   // suscripciones
        public DateTime? VigenteHasta { get; set; }
        public string TipoTexto { get { return TextoMovimiento.Texto(Tipo); } }
        public int? PagoId { get; set; }          // filas que vienen de Pago (pagos de pedido y suscripciones)
        public int? TransaccionId { get; set; }   // filas que vienen de Transaccion (Liberacion / Reembolso)
        public int? ReembolsoId { get; set; }
    }
}
