using BE;
using DAL;
using Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BLL
{
    public class PagoBLL
    {
        private static readonly string[] MediosPermitidos = { "TarjetaCredito", "TarjetaDebito" };

        private PedidoBLL pedidoBLL = new PedidoBLL();
        private PedidoDAL pedidoDAL = new PedidoDAL();
        private PagoDAL pagoDAL = new PagoDAL();
        private EscrowDAL escrowDAL = new EscrowDAL();
        private FacturaBLL facturaBLL = new FacturaBLL();

        // Devuelve el pedido solo si el usuario logueado es el cliente y está pendiente de pago
        public PedidoBE GetPedidoAPagar(int pPedidoId)
        {
            PedidoBE pedido = pedidoBLL.GetDetalle(pPedidoId);
            if (pedido == null)
                throw new Exception("El pedido no existe o no le pertenece.");

            if (pedido.ClienteId != SessionManager.User.ID)
                throw new Exception("Solo el cliente puede pagar el pedido.");

            if (!pedidoBLL.AccionesDisponibles(pedido).PuedePagar)
                throw new Exception("El pedido no está pendiente de pago.");

            return pedido;
        }

        // Neto + IVA. También valida que el cliente tenga datos fiscales (si no, no se puede facturar).
        public ResumenCobroBE GetResumenCobro(PedidoBE pedido)
        {
            facturaBLL.ObtenerDatosParaFacturar(SessionManager.User.ID);
            return FacturaBLL.CalcularCobro(pedido.MontoTotal);
        }

        public static bool MedioValido(string medio)
        {
            return MediosPermitidos.Contains(medio);
        }

        // Validación de formato antes de llamar a la pasarela (no guarda nada)
        public void ValidarDatosTarjeta(string pMedioPago, string pNumeroTarjeta, string pTitular, string pVencimiento, string pCvv)
        {
            if (string.IsNullOrWhiteSpace(pMedioPago) || string.IsNullOrWhiteSpace(pNumeroTarjeta) ||
                string.IsNullOrWhiteSpace(pTitular) || string.IsNullOrWhiteSpace(pVencimiento) ||
                string.IsNullOrWhiteSpace(pCvv))
                throw new Exception("Existen campos obligatorios vacíos.");

            if (!MediosPermitidos.Contains(pMedioPago))
                throw new Exception("El medio de pago seleccionado no es válido.");

            string numero = Regex.Replace(pNumeroTarjeta, @"[\s\-]", "");
            if (!Regex.IsMatch(numero, @"^\d{16}$"))
                throw new Exception("El número de tarjeta debe tener 16 dígitos.");

            if (pTitular.Trim().Length > 100)
                throw new Exception("El nombre del titular supera la longitud máxima permitida.");

            if (!Regex.IsMatch(pCvv.Trim(), @"^\d{3,4}$"))
                throw new Exception("El código de seguridad no es válido.");

            string titular = pTitular.Trim();
            if (!Regex.IsMatch(titular, @"^(?=.*\p{L})[\p{L}\s'.\-]{3,100}$"))
                throw new Exception("El nombre del titular solo debe contener letras.");

            Match mv = Regex.Match(pVencimiento.Trim(), @"^(0[1-9]|1[0-2])/(\d{2})$");
            if (!mv.Success)
                throw new Exception("El vencimiento debe tener el formato MM/AA.");

            var vence = new DateTime(2000 + int.Parse(mv.Groups[2].Value), int.Parse(mv.Groups[1].Value), 1).AddMonths(1);
            if (vence <= DateTime.Today)
                throw new Exception("La tarjeta está vencida.");
        }

        // Persistencia, DESPUÉS de consultar la pasarela. Solo escribe si el pago fue aprobado.
        /*public int RegistrarResultadoPago(int pPedidoId, string pMedioPago, string pEstadoPasarela, decimal pMontoPasarela)
        {
            PedidoBE pedido = GetPedidoAPagar(pPedidoId);

            // Rechazado: no se guarda nada y el pedido sigue en PendientePago para reintentar
            if (pEstadoPasarela != EstadoPago.Aprobado)
                throw new Exception("El pago fue rechazado por la pasarela. Verifique los datos o pruebe con otra tarjeta.");

            // La pasarela debe haber cobrado exactamente el monto del pedido
            if (pMontoPasarela != pedido.MontoTotal)
                throw new Exception("El monto procesado no coincide con el del pedido.");

            if (!MediosPermitidos.Contains(pMedioPago))
                throw new Exception("El medio de pago seleccionado no es válido.");

            int clienteId = SessionManager.User.ID;
            DateTime ahora = DateTime.Now;
            int pagoId = 0, escrowId = 0;

            // Todo o nada: Pago + estado + PagoId + Escrow
            TransaccionDB.Ejecutar(tx =>
            {
                pagoId = pagoDAL.InsertPago(clienteId, pedido.MontoTotal, ahora, EstadoPago.Aprobado, pMedioPago, tx);

                if (!pedidoDAL.CambiarEstado(pedido.PedidoId, EstadoPedido.PendientePago, EstadoPedido.EnProgreso, tx))
                    throw new Exception("El pedido cambió de estado. Actualice la página.");

                pagoDAL.AsignarPagoAPedido(pedido.PedidoId, pagoId, tx);
                escrowId = escrowDAL.InsertEscrow(pedido.PedidoId, pedido.MontoTotal, ahora, tx);
            });

            EventoBLL.Insert(Operacion.PagarPedido);

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(pagoId.ToString(), "Pago");
            dv.UpdateDV(pedido.PedidoId.ToString(), "Pedido");
            dv.UpdateDV(escrowId.ToString(), "Escrow");

            return pagoId;
        }*/

        public int RegistrarResultadoPago(int pPedidoId, string pMedioPago, string pEstadoPasarela, decimal pMontoPasarela)
        {
            PedidoBE pedido = GetPedidoAPagar(pPedidoId);
            ResumenCobroBE resumen = GetResumenCobro(pedido);
            DatosFiscalesBE fiscal = facturaBLL.ObtenerDatosParaFacturar(SessionManager.User.ID);

            if (pEstadoPasarela != EstadoPago.Aprobado)
                throw new Exception("El pago fue rechazado por la pasarela. Verifique los datos o pruebe con otra tarjeta.");

            // La pasarela debe haber cobrado exactamente neto + IVA
            if (pMontoPasarela != resumen.Total)
                throw new Exception("El monto procesado no coincide con el del pedido.");

            if (!MediosPermitidos.Contains(pMedioPago))
                throw new Exception("El medio de pago seleccionado no es válido.");

            int clienteId = SessionManager.User.ID;
            DateTime ahora = DateTime.Now;
            int pagoId = 0, escrowId = 0, facturaId = 0;

            // Todo o nada: Pago + estado + PagoId + Escrow + Factura
            TransaccionDB.Ejecutar(tx =>
            {
                // El Pago guarda lo que se cobró (con IVA)
                pagoId = pagoDAL.InsertPago(clienteId, resumen.Total, ahora, EstadoPago.Aprobado, pMedioPago, tx);

                if (!pedidoDAL.CambiarEstado(pedido.PedidoId, EstadoPedido.PendientePago, EstadoPedido.EnProgreso, tx))
                    throw new Exception("El pedido cambió de estado. Actualice la página.");

                pagoDAL.AsignarPagoAPedido(pedido.PedidoId, pagoId, tx);

                // El Escrow retiene solo el neto: el IVA no es plata del artista ni de SafeArt
                escrowId = escrowDAL.InsertEscrow(pedido.PedidoId, pedido.MontoTotal, ahora, tx);

                facturaId = facturaBLL.Emitir(clienteId, pagoId, pedido.PedidoId, null,
                    "Pedido #" + pedido.PedidoId + " - " + pedido.TituloServicio,
                    resumen, fiscal, ahora, tx);
            });

            EventoBLL.Insert(Operacion.PagarPedido, null, EventoBLL.FormatearDetalleId(pagoId));
            //EventoBLL.Insert(Operacion.EmitirFactura);   // agregá esta Operacion

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(pagoId.ToString(), "Pago");
            dv.UpdateDV(pedido.PedidoId.ToString(), "Pedido");
            dv.UpdateDV(escrowId.ToString(), "Escrow");
            dv.UpdateDV(facturaId.ToString(), "Factura");

            return pagoId;
        }
    }
}