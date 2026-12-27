using BE;
using DAL;
using System;

namespace BLL
{
    public class EscrowBLL
    {
        private EscrowDAL escrowDAL = new EscrowDAL();
        private TransaccionBLL transaccionBLL = new TransaccionBLL();

        // PASO 1 (fuera de la transacción): calcula el reparto.
        // pctCliente = % del dinero retenido que vuelve al cliente (sin comisión).
        // La comisión se descuenta SOLO de la parte del artista.
        public PlanDistribucion Planificar(int pedidoId, decimal pctCliente)
        {
            if (pctCliente < 0 || pctCliente > 100)
                throw new Exception("El porcentaje debe estar entre 0 y 100.");

            EscrowBE escrow = escrowDAL.GetByPedido(pedidoId);
            if (escrow == null)
                throw new Exception("El pedido no tiene fondos retenidos.");

            if (escrow.Estado != EstadoEscrow.Retenido)
                throw new Exception("Los fondos de este pedido ya fueron liquidados.");

            if (!escrow.ComisionId.HasValue || !escrow.PorcentajeComision.HasValue)
                throw new Exception("El pedido no tiene una comisión asociada.");

            decimal total = escrow.MontoRetenido;
            decimal reembolso = Redondear(total * pctCliente / 100m);
            decimal resto = total - reembolso;
            decimal comision = Redondear(resto * escrow.PorcentajeComision.Value / 100m);
            decimal liberacion = resto - comision;
            decimal reembolsoIva = Redondear(reembolso * FacturaBLL.AlicuotaIva / 100m);

            string estadoFinal;
            if (reembolso == total) estadoFinal = EstadoEscrow.Reembolsado;
            else if (reembolso == 0) estadoFinal = EstadoEscrow.Liberado;
            else estadoFinal = EstadoEscrow.Distribuido;

            return new PlanDistribucion
            {
                EscrowId = escrow.EscrowId,
                ComisionId = escrow.ComisionId.Value,
                Reembolso = reembolso,
                ReembolsoIva = reembolsoIva,
                Liberacion = liberacion,
                Comision = comision,
                EstadoEscrow = estadoFinal
            };
        }

        // PASO 2 (dentro del TransaccionDB.Ejecutar del llamador): liquida el Escrow
        // y crea solo las transacciones con monto > 0.
        public void Aplicar(PlanDistribucion plan, TransaccionDB tx)
        {
            DateTime ahora = DateTime.Now;

            // UPDATE condicional: si otro proceso ya lo liquidó, se revierte todo
            if (!escrowDAL.Liquidar(plan.EscrowId, plan.EstadoEscrow, ahora, tx))
                throw new Exception("Los fondos de este pedido ya fueron liquidados.");

            /*if (plan.Reembolso > 0)
                plan.TransaccionIds.Add(transaccionBLL.Registrar(plan.EscrowId, TipoTransaccion.Reembolso, plan.Reembolso, ahora, tx));*/

            if (plan.Reembolso > 0)
                plan.TransaccionIds.Add(transaccionBLL.Registrar(plan.EscrowId, TipoTransaccion.Reembolso,
                    plan.Reembolso + plan.ReembolsoIva, ahora, tx));

            if (plan.Liberacion > 0)
                plan.TransaccionIds.Add(transaccionBLL.Registrar(plan.EscrowId, TipoTransaccion.Liberacion, plan.Liberacion, ahora, tx));

            if (plan.Comision > 0)
                plan.TransaccionIds.Add(transaccionBLL.Registrar(plan.EscrowId, TipoTransaccion.Comision, plan.Comision, ahora, tx));
        }

        // PASO 3 (después del commit): dígitos verificadores
        public void ActualizarDV(PlanDistribucion plan)
        {
            foreach (int id in plan.TransaccionIds)
                EventoBLL.Insert(Operacion.RegistrarTransaccion);   // un evento por transacción, como antes

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(plan.EscrowId.ToString(), "Escrow");
            foreach (int id in plan.TransaccionIds)
                dv.UpdateDV(id.ToString(), "Transaccion");
        }

        private static decimal Redondear(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }
    }
}