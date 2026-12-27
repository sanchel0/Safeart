using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public static class TextoMovimiento
    {
        public static string Texto(TipoMovimientoFinanciero t)
        {
            switch (t)
            {
                case TipoMovimientoFinanciero.PagoPedido: return "Pago de pedido";
                case TipoMovimientoFinanciero.ReembolsoPedido: return "Reembolso";
                case TipoMovimientoFinanciero.LiberacionEscrow: return "Cobro de pedido";
                case TipoMovimientoFinanciero.PagoSuscripcion: return "Suscripción";
                default: return t.ToString();
            }
        }
    }
}
