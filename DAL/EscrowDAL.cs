using BE;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class EscrowDAL
    {
        // Crea el Escrow Retenido con la comisión vigente. Falla si no hay comisión activa.
        public int InsertEscrow(int pedidoId, decimal monto, DateTime fecha, TransaccionDB tx)
        {
            object comision = tx.ExecuteScalar(
                "SELECT TOP 1 ComisionId FROM Comision WHERE Activa = 1 ORDER BY FechaDesde DESC;");

            if (comision == null || comision == DBNull.Value)
                throw new Exception("No hay una comisión activa configurada. No se puede procesar el pago.");

            string query = @"
                INSERT INTO Escrow (PedidoId, ComisionId, Estado, MontoRetenido, FechaCreacion, DVH)
                VALUES (@PedidoId, @ComisionId, @Estado, @Monto, @Fecha, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@PedidoId", SqlDbType.Int) { Value = pedidoId },
                new SqlParameter("@ComisionId", SqlDbType.Int) { Value = Convert.ToInt32(comision) },
                new SqlParameter("@Estado", SqlDbType.VarChar, 30) { Value = EstadoEscrow.Retenido },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = monto },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = fecha },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        // null si el pedido no tiene Escrow (nunca se pagó)
        public EscrowBE GetByPedido(int pedidoId)
        {
            string query = @"
                SELECT e.EscrowId, e.PedidoId, e.ComisionId, e.Estado, e.MontoRetenido,
                       e.FechaCreacion, e.FechaLiquidacion, e.DVH, c.Porcentaje
                FROM Escrow e
                LEFT JOIN Comision c ON c.ComisionId = e.ComisionId
                WHERE e.PedidoId = @P;";

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@P", SqlDbType.Int) { Value = pedidoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                if (!r.Read()) return null;

                return new EscrowBE
                {
                    EscrowId = Convert.ToInt32(r["EscrowId"]),
                    PedidoId = Convert.ToInt32(r["PedidoId"]),
                    ComisionId = r["ComisionId"] != DBNull.Value ? Convert.ToInt32(r["ComisionId"]) : (int?)null,
                    Estado = r["Estado"].ToString(),
                    MontoRetenido = Convert.ToDecimal(r["MontoRetenido"]),
                    FechaCreacion = Convert.ToDateTime(r["FechaCreacion"]),
                    FechaLiquidacion = r["FechaLiquidacion"] != DBNull.Value ? Convert.ToDateTime(r["FechaLiquidacion"]) : (DateTime?)null,
                    DVH = r["DVH"].ToString(),
                    PorcentajeComision = r["Porcentaje"] != DBNull.Value ? Convert.ToDecimal(r["Porcentaje"]) : (decimal?)null
                };
            }
        }

        // UPDATE condicional: solo si sigue Retenido. false = otro proceso ya lo liquidó.
        public bool Liquidar(int escrowId, string estadoNuevo, DateTime fecha, TransaccionDB tx)
        {
            string query = @"
                UPDATE Escrow SET Estado = @Nuevo, FechaLiquidacion = @Fecha
                WHERE EscrowId = @Id AND Estado = @Retenido;";

            SqlParameter[] ps =
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = escrowId },
                new SqlParameter("@Nuevo", SqlDbType.VarChar, 30) { Value = estadoNuevo },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = fecha },
                new SqlParameter("@Retenido", SqlDbType.VarChar, 30) { Value = EstadoEscrow.Retenido }
            };

            return tx.ExecuteNonQuery(query, ps) == 1;
        }
    }
}