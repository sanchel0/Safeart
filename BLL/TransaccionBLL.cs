using BE;
using DAL;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class TransaccionBLL
    {
        private TransaccionDAL transaccionDAL = new TransaccionDAL();

        // Usada por EscrowBLL dentro de la transacción de cierre. Nunca inserta montos <= 0.
        internal int Registrar(int escrowId, string tipo, decimal monto, DateTime fecha, TransaccionDB tx)
        {
            if (monto <= 0)
                throw new Exception("No se puede registrar una transacción sin monto.");

            // 1. Insertar en la base de datos y obtener el ID generado
            return transaccionDAL.Insert(new TransaccionBE
            {
                EscrowId = escrowId,
                Tipo = tipo,
                Monto = monto,
                Fecha = fecha
            }, tx);

            // 2. Registrar el evento en la bitácora de auditoría
            //EventoBLL.Insert(Operacion.RegistrarTransaccion);

            // 3. Actualizar el Dígito Verificador (DVH y DVV) de la tabla Transaccion
            //new DigitoVerificadorBLL().UpdateDV(transaccionId.ToString(), "Transaccion");

            //return transaccionId;
        }

        // Solo las partes del pedido pueden ver sus transacciones
        public List<TransaccionBE> GetByPedido(int pedidoId)
        {
            if (new PedidoBLL().GetDetalle(pedidoId) == null)
                throw new Exception("El pedido no existe o no le pertenece.");

            return transaccionDAL.GetByPedido(pedidoId);
        }
    }
}