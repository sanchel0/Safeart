using BE;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class PagoDAL
    {
        // Inserta un pago utilizando una transacción atómica (TransaccionDB)
        public int InsertPago(int usuarioId, decimal monto, DateTime fecha, string estado, string medioPago, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO Pago (UsuarioId, Monto, Fecha, Estado, MedioPago, DVH)
                VALUES (@UsuarioId, @Monto, @Fecha, @Estado, @MedioPago, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = usuarioId },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = monto },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = fecha },
                new SqlParameter("@Estado", SqlDbType.VarChar, 20) { Value = estado },
                new SqlParameter("@MedioPago", SqlDbType.VarChar, 30) { Value = medioPago },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        // Asocia el pago al pedido (solo si todavía no tiene pago asignado)
        public void AsignarPagoAPedido(int pedidoId, int pagoId, TransaccionDB tx)
        {
            string query = "UPDATE Pedido SET PagoId = @PagoId WHERE PedidoId = @PedidoId AND PagoId IS NULL";

            SqlParameter[] ps =
            {
                new SqlParameter("@PedidoId", SqlDbType.Int) { Value = pedidoId },
                new SqlParameter("@PagoId", SqlDbType.Int) { Value = pagoId }
            };

            if (tx.ExecuteNonQuery(query, ps) == 0)
                throw new Exception("El pedido ya tiene un pago asociado.");
        }
    }
}