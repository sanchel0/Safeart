using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    // Ingreso de la empresa: pago de suscripción de un artista o comisión sobre una transacción
    public class IngresoPlataformaBE
    {
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }       // Suscripcion | Comision
        public string Detalle { get; set; }    // plan o servicio
        public string Usuario { get; set; }    // artista que pagó / de quien se descontó
        public int? PedidoId { get; set; }     // solo comisiones
        public decimal Monto { get; set; }
    }
}
