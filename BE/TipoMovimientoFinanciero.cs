using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public enum TipoMovimientoFinanciero
    {
        PagoPedido = 1,         // cliente
        ReembolsoPedido = 2,    // cliente
        LiberacionEscrow = 3,   // artista
        PagoSuscripcion = 4     // artista
    }
}
