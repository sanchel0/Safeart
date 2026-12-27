using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Safeart
{
    // Lo que las páginas necesitan saber después de pagar
    public class ResultadoCheckout
    {
        public int PagoId { get; set; }
        public bool FacturaEnviadaPorMail { get; set; }
    }

    // Patrón Facade: oculta la orquestación del pago (validar tarjeta, calcular monto,
    // pasarela, persistir, enviar factura) detrás de dos métodos.
    // Vive en presentación porque PasarelaService (.asmx) pertenece a esta capa.
    public class CheckoutFacade
    {
        private readonly PagoBLL _pagoBLL = new PagoBLL();
        private readonly SuscripcionBLL _suscripcionBLL = new SuscripcionBLL();
        private readonly PasarelaService _pasarela = new PasarelaService();

        public ResultadoCheckout PagarPedido(int pedidoId, string medio, string numeroTarjeta,
            string titular, string vencimiento, string cvv)
        {
            // 1. Formato de la tarjeta (no escribe nada)
            _pagoBLL.ValidarDatosTarjeta(medio, numeroTarjeta, titular, vencimiento, cvv);

            // 2. Monto real con IVA (nunca el de la página)
            PedidoBE pedido = _pagoBLL.GetPedidoAPagar(pedidoId);
            ResumenCobroBE resumen = _pagoBLL.GetResumenCobro(pedido);

            // 3. Pasarela
            RespuestaPago respuesta = CobrarEnPasarela(medio, numeroTarjeta, resumen.Total);

            // 4. Persistir (pago + escrow + factura)
            int pagoId = _pagoBLL.RegistrarResultadoPago(pedidoId, medio, respuesta.Estado, respuesta.Monto);

            // 5. Factura por mail (best effort: el pago ya está hecho)
            return new ResultadoCheckout { PagoId = pagoId, FacturaEnviadaPorMail = IntentarEnviarFactura(pagoId) };
        }

        public ResultadoCheckout PagarSuscripcion(int planId, string medio, string numeroTarjeta,
            string titular, string vencimiento, string cvv)
        {
            _pagoBLL.ValidarDatosTarjeta(medio, numeroTarjeta, titular, vencimiento, cvv);

            PlanSuscripcionBE plan = _suscripcionBLL.GetPlanAContratar(planId);
            ResumenCobroBE resumen = _suscripcionBLL.GetResumenCobro(plan);

            RespuestaPago respuesta = CobrarEnPasarela(medio, numeroTarjeta, resumen.Total);

            // 4. Persistir (pago + suscripción + factura)
            int pagoId = _suscripcionBLL.RegistrarPago(planId, medio, respuesta.Estado, respuesta.Monto);

            return new ResultadoCheckout { PagoId = pagoId, FacturaEnviadaPorMail = IntentarEnviarFactura(pagoId) };
        }

        // El número se limpia acá: la validación de formato recibe el original, la pasarela el limpio
        private RespuestaPago CobrarEnPasarela(string medio, string numeroTarjeta, decimal total)
        {
            string numeroLimpio = Regex.Replace(numeroTarjeta ?? "", @"[\s\-]", "");

            try
            {
                return _pasarela.ProcesarPago(medio, numeroLimpio, total);
            }
            catch (CertificadoPlataformaException ex)
            {
                throw new Exception(ex.Message);
            }
            catch (Exception)
            {
                throw new Exception("No se pudo comunicar con la pasarela de pagos. Intente nuevamente.");
            }
        }

        private static bool IntentarEnviarFactura(int pagoId)
        {
            try
            {
                new FacturaBLL().EnviarFactura(pagoId);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}