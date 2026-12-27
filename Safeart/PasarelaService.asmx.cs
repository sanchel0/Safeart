using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace Safeart
{
    // Lo que devuelve la "pasarela". Son los datos que SafeArt necesita para llenar la tabla Pago.
    public class RespuestaPago
    {
        public string Estado { get; set; }      // "Aprobado" | "Rechazado"
        public decimal Monto { get; set; }
        public string MedioPago { get; set; }
        public DateTime Fecha { get; set; }
    }

    // Simula una pasarela de pagos externa (tipo Mercado Pago / Stripe).
    // Es solo para el TP: no cobra dinero real ni guarda nada.
    [WebService(Namespace = "http://safeart.tp/pasarela/", Description = "Pasarela de pago simulada para SafeArt")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class PasarelaService : WebService
    {
        // Regla de la simulacion: rechaza si la tarjeta termina en 0000, aprueba en cualquier otro caso.
        [WebMethod(Description = "Procesa un pago. Devuelve Aprobado o Rechazado.")]
        public RespuestaPago ProcesarPago(string medioPago, string numeroTarjeta, decimal monto)
        {
            bool datosValidos = monto > 0
                                && !string.IsNullOrWhiteSpace(medioPago)
                                && !string.IsNullOrWhiteSpace(numeroTarjeta);

            // Sin certificado vigente, la plataforma no puede procesar pagos con tarjeta
            CertificadoPlataforma.ValidarVigencia(CertificadoPlataforma.RutaPorDefecto);

            bool aprobado = datosValidos && !numeroTarjeta.Trim().EndsWith("0000");

            return new RespuestaPago
            {
                Estado = aprobado ? "Aprobado" : "Rechazado",
                Monto = monto,
                MedioPago = medioPago,
                Fecha = DateTime.Now
            };
        }

        // Lo que devuelve una transferencia saliente (Retiro o Reembolso)
        public class RespuestaPayout
        {
            public string Estado { get; set; }        // "Transferido" | "Fallido"
            public decimal Monto { get; set; }
            //public string CuentaDestino { get; set; }  // El Alias, CVU o Email
            public DateTime Fecha { get; set; }
            public string MensajeError { get; set; }
        }

        // (Dentro de la clase PasarelaService existente)
        [WebMethod(Description = "Simula una transferencia saliente (Liberación de fondos a artista o reembolso a cliente).")]
        public RespuestaPayout ProcesarPayout(decimal monto)
        {
            // Reglas de simulación simple para el TP:
            // Si el monto es mayor a 0 se aprueba la transferencia.
            bool datosValidos = monto > 0;

            bool transferido = datosValidos;

            return new RespuestaPayout
            {
                Estado = transferido ? "Transferido" : "Fallido",
                Monto = monto,
                Fecha = DateTime.Now,
                MensajeError = transferido ? string.Empty : "La cuenta destino rechazó la transferencia."
            };
        }
        /*public RespuestaPayout ProcesarPayout(string tipoCuenta, string cuentaDestino, decimal monto)
        {
            // Reglas de simulación simple para el TP:
            // Si el monto es mayor a 0 y la cuenta no está vacía, se aprueba la transferencia.
            bool datosValidos = monto > 0
                                && !string.IsNullOrWhiteSpace(tipoCuenta)
                                && !string.IsNullOrWhiteSpace(cuentaDestino);

            // Simulación: Si cuentaDestino la palabra "error", simula fallo bancario
            bool transferido = datosValidos && !cuentaDestino.ToLower().Contains("error");

            return new RespuestaPayout
            {
                Estado = transferido ? "Transferido" : "Fallido",
                Monto = monto,
                CuentaDestino = cuentaDestino,
                Fecha = DateTime.Now,
                MensajeError = transferido ? string.Empty : "La cuenta destino rechazó la transferencia."
            };
        }*/
    }
}
