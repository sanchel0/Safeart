using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class TransaccionDAL
    {
        public int Insert(TransaccionBE t, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO Transaccion (EscrowId, Tipo, Monto, Fecha, DVH)
                VALUES (@EscrowId, @Tipo, @Monto, @Fecha, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@EscrowId", SqlDbType.Int) { Value = t.EscrowId },
                new SqlParameter("@Tipo", SqlDbType.VarChar, 30) { Value = t.Tipo },
                new SqlParameter("@Monto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = t.Monto },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = t.Fecha },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        public List<TransaccionBE> GetByPedido(int pedidoId)
        {
            string query = @"
                SELECT t.TransaccionId, t.EscrowId, t.Tipo, t.Monto, t.Fecha, t.DVH
                FROM Transaccion t
                INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
                WHERE e.PedidoId = @P
                ORDER BY t.Fecha, t.TransaccionId;";

            var lista = new List<TransaccionBE>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@P", SqlDbType.Int) { Value = pedidoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");

                while (r.Read())
                {
                    lista.Add(new TransaccionBE
                    {
                        TransaccionId = Convert.ToInt32(r["TransaccionId"]),
                        EscrowId = Convert.ToInt32(r["EscrowId"]),
                        Tipo = r["Tipo"].ToString(),
                        Monto = Convert.ToDecimal(r["Monto"]),
                        Fecha = Convert.ToDateTime(r["Fecha"]),
                        DVH = r["DVH"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}