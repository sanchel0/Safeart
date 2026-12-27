using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class SuscripcionDAL
    {
        public int Insert(SuscripcionBE s, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO Suscripcion (PagoId, UsuarioId, PlanSuscripcionId, FechaInicio, FechaVencimiento, PrecioContratado, Estado, DVH)
                VALUES (@PagoId, @UsuarioId, @PlanId, @Inicio, @Vence, @Precio, @Estado, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@PagoId", SqlDbType.Int) { Value = s.PagoId },
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = s.UsuarioId },
                new SqlParameter("@PlanId", SqlDbType.Int) { Value = s.PlanSuscripcionId },
                new SqlParameter("@Inicio", SqlDbType.DateTime) { Value = s.FechaInicio },
                new SqlParameter("@Vence", SqlDbType.DateTime) { Value = s.FechaVencimiento },
                new SqlParameter("@Precio", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = s.PrecioContratado },
                new SqlParameter("@Estado", SqlDbType.VarChar, 20) { Value = s.Estado },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        // Marca VENCIDA lo que ya terminó y devuelve los ids tocados (para recalcular su DV)
        public List<int> ExpirarVencidas(int usuarioId, DateTime ahora, TransaccionDB tx)
        {
            object r = tx.ExecuteScalar(@"
                DECLARE @Ids TABLE (Id INT);
                UPDATE Suscripcion SET Estado = @Vencida
                OUTPUT inserted.SuscripcionId INTO @Ids
                WHERE UsuarioId = @U AND Estado = @Activa AND FechaVencimiento <= @Ahora;
                SELECT STUFF((SELECT ',' + CAST(Id AS VARCHAR(12)) FROM @Ids FOR XML PATH('')), 1, 1, '');",
                new SqlParameter[]
                {
                    new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId },
                    new SqlParameter("@Ahora", SqlDbType.DateTime) { Value = ahora },
                    new SqlParameter("@Vencida", SqlDbType.VarChar, 20) { Value = EstadoSuscripcion.Vencida },
                    new SqlParameter("@Activa", SqlDbType.VarChar, 20) { Value = EstadoSuscripcion.Activa }
                });

            var ids = new List<int>();
            if (r != null && r != DBNull.Value)
                foreach (string id in r.ToString().Split(',')) ids.Add(int.Parse(id));
            return ids;
        }

        // Cambia el estado solo si sigue siendo el esperado (evita cancelar dos veces)
        public bool CambiarEstado(int suscripcionId, string anterior, string nuevo, TransaccionDB tx)
        {
            object r = tx.ExecuteScalar(@"
                UPDATE Suscripcion SET Estado = @Nuevo WHERE SuscripcionId = @Id AND Estado = @Anterior;
                SELECT @@ROWCOUNT;",
                new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = suscripcionId },
                    new SqlParameter("@Anterior", SqlDbType.VarChar, 20) { Value = anterior },
                    new SqlParameter("@Nuevo", SqlDbType.VarChar, 20) { Value = nuevo }
                });
            return Convert.ToInt32(r) == 1;
        }

        private const string QueryUltimo =
            "SELECT MAX(FechaVencimiento) FROM Suscripcion WHERE UsuarioId = @U AND Estado <> @Reembolsada;";

        private static SqlParameter[] ParametrosUltimo(int usuarioId)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId },
                new SqlParameter("@Reembolsada", SqlDbType.VarChar, 20) { Value = EstadoSuscripcion.Reembolsada }
            };
        }

        public DateTime? GetUltimoVencimiento(int usuarioId, TransaccionDB tx)
        {
            object r = tx.ExecuteScalar(QueryUltimo, ParametrosUltimo(usuarioId));
            return r == null || r == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r);
        }

        public DateTime? GetUltimoVencimiento(int usuarioId)
        {
            object r = ConnectionDB.ExecuteScalar(QueryUltimo, CommandType.Text, ParametrosUltimo(usuarioId));
            if (r == null) throw new Exception("Error al consultar la suscripción.");
            return r == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r);
        }

        // La suscripción que rige ahora (las reembolsadas no cuentan)
        public SuscripcionBE GetVigente(int usuarioId, DateTime ahora)
        {
            string query = @"
                SELECT TOP 1 s.SuscripcionId, s.PagoId, s.UsuarioId, s.PlanSuscripcionId, s.FechaInicio,
                       s.FechaVencimiento, s.PrecioContratado, s.Estado, s.DVH, pl.Nombre
                FROM Suscripcion s
                INNER JOIN PlanSuscripcion pl ON pl.PlanSuscripcionId = s.PlanSuscripcionId
                WHERE s.UsuarioId = @U AND s.FechaInicio <= @Ahora AND s.FechaVencimiento > @Ahora
                      AND s.Estado <> @Reembolsada
                ORDER BY s.FechaInicio DESC;";

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId },
                new SqlParameter("@Ahora", SqlDbType.DateTime) { Value = ahora },
                new SqlParameter("@Reembolsada", SqlDbType.VarChar, 20) { Value = EstadoSuscripcion.Reembolsada }
            }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                if (!r.Read()) return null;

                return new SuscripcionBE
                {
                    SuscripcionId = Convert.ToInt32(r["SuscripcionId"]),
                    PagoId = Convert.ToInt32(r["PagoId"]),
                    UsuarioId = Convert.ToInt32(r["UsuarioId"]),
                    PlanSuscripcionId = Convert.ToInt32(r["PlanSuscripcionId"]),
                    FechaInicio = Convert.ToDateTime(r["FechaInicio"]),
                    FechaVencimiento = Convert.ToDateTime(r["FechaVencimiento"]),
                    PrecioContratado = Convert.ToDecimal(r["PrecioContratado"]),
                    Estado = r["Estado"].ToString(),
                    DVH = r["DVH"].ToString(),
                    NombrePlan = r["Nombre"].ToString()
                };
            }
        }

        // PagoId -> Estado, para la grilla de pagos
        public Dictionary<int, string> GetEstadosPorPago(int usuarioId)
        {
            var estados = new Dictionary<int, string>();
            using (SqlDataReader r = ConnectionDB.ExecuteReader(
                "SELECT PagoId, Estado FROM Suscripcion WHERE UsuarioId = @U;", CommandType.Text,
                new SqlParameter[] { new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                while (r.Read()) estados[Convert.ToInt32(r["PagoId"])] = r["Estado"].ToString();
            }
            return estados;
        }
    }
}