using BE;
using Services;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DisputaDAL
    {
        public int Insert(DisputaBE d, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO Disputa (PedidoId, UsuarioId, Descripcion, FechaApertura, DVH)
                VALUES (@PedidoId, @UsuarioId, @Descripcion, @Fecha, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@PedidoId", SqlDbType.Int) { Value = d.PedidoId },
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = d.UsuarioId },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 1000) { Value = d.Descripcion },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = d.FechaApertura },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = d.DVH ?? string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        // null si el pedido no tuvo disputa
        public DisputaBE GetByPedido(int pPedidoId)
        {
            string query = @"
                SELECT d.DisputaId, d.PedidoId, d.UsuarioId, d.Descripcion, d.FechaApertura, d.Resolucion,
                       d.PorcentajeCliente, d.AdministradorId, d.FechaResolucion, d.DVH,
                       u.Username AS AbiertaPor, a.Username AS AdminUsername
                FROM Disputa d
                INNER JOIN Usuario u ON u.UsuarioId = d.UsuarioId
                LEFT JOIN Usuario a ON a.UsuarioId = d.AdministradorId
                WHERE d.PedidoId = @P;";

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@P", SqlDbType.Int) { Value = pPedidoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");

                if (!r.Read()) return null;

                return new DisputaBE
                {
                    DisputaId = Convert.ToInt32(r["DisputaId"]),
                    PedidoId = Convert.ToInt32(r["PedidoId"]),
                    UsuarioId = Convert.ToInt32(r["UsuarioId"]),
                    Descripcion = r["Descripcion"].ToString(),
                    FechaApertura = Convert.ToDateTime(r["FechaApertura"]),
                    Resolucion = r["Resolucion"] != DBNull.Value ? r["Resolucion"].ToString() : null,
                    PorcentajeCliente = r["PorcentajeCliente"] != DBNull.Value ? Convert.ToDecimal(r["PorcentajeCliente"]) : (decimal?)null,
                    AdministradorId = r["AdministradorId"] != DBNull.Value ? Convert.ToInt32(r["AdministradorId"]) : (int?)null,
                    FechaResolucion = r["FechaResolucion"] != DBNull.Value ? Convert.ToDateTime(r["FechaResolucion"]) : (DateTime?)null,
                    DVH = r["DVH"].ToString(),
                    AbiertaPorUsername = DescifrarOpcional(r["AbiertaPor"]) ?? string.Empty,
                    AdministradorUsername = DescifrarOpcional(r["AdminUsername"])
                };
            }
        }

        private static string DescifrarOpcional(object valor)
        {
            if (valor == null || valor == DBNull.Value) return null;
            string texto = valor.ToString();
            return string.IsNullOrWhiteSpace(texto) ? null : CryptoManager.Decrypt(texto);
        }

        public void Resolver(int disputaId, string resolucion, decimal pctCliente, int adminId, DateTime fecha, TransaccionDB tx)
        {
            string query = @"
                UPDATE Disputa
                SET Resolucion = @R, PorcentajeCliente = @P, AdministradorId = @A, FechaResolucion = @F
                WHERE DisputaId = @Id AND Resolucion IS NULL;";

            SqlParameter[] ps =
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = disputaId },
                new SqlParameter("@R", SqlDbType.NVarChar, 1000) { Value = resolucion },
                new SqlParameter("@P", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = pctCliente },
                new SqlParameter("@A", SqlDbType.Int) { Value = adminId },
                new SqlParameter("@F", SqlDbType.DateTime) { Value = fecha }
            };

            if (tx.ExecuteNonQuery(query, ps) != 1)
                throw new Exception("La disputa ya fue resuelta.");
        }

        // vista: "Abiertas" | "Resueltas" | "Todas"
        public System.Collections.Generic.List<DisputaBE> GetAll(string vista)
        {
            string where = vista == "Abiertas" ? "WHERE d.Resolucion IS NULL"
                         : vista == "Resueltas" ? "WHERE d.Resolucion IS NOT NULL" : "";

            string query = @"
        SELECT d.DisputaId, d.PedidoId, d.UsuarioId, d.Descripcion, d.FechaApertura, d.Resolucion,
               d.PorcentajeCliente, d.AdministradorId, d.FechaResolucion, d.DVH,
               u.Username AS AbiertaPor, ad.Username AS AdminUsername,
               s.Titulo, c.Username AS Cliente, ar.Username AS Artista, p.MontoTotal
        FROM Disputa d
        INNER JOIN Usuario u ON u.UsuarioId = d.UsuarioId
        LEFT JOIN Usuario ad ON ad.UsuarioId = d.AdministradorId
        INNER JOIN Pedido p ON p.PedidoId = d.PedidoId
        INNER JOIN Servicio s ON s.ServicioId = p.ServicioId
        INNER JOIN Usuario c ON c.UsuarioId = p.ClienteId
        INNER JOIN Usuario ar ON ar.UsuarioId = p.ArtistaId " + where + @"
        ORDER BY d.FechaApertura DESC;";

            var lista = new System.Collections.Generic.List<DisputaBE>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");

                while (r.Read())
                {
                    lista.Add(new DisputaBE
                    {
                        DisputaId = Convert.ToInt32(r["DisputaId"]),
                        PedidoId = Convert.ToInt32(r["PedidoId"]),
                        UsuarioId = Convert.ToInt32(r["UsuarioId"]),
                        Descripcion = r["Descripcion"].ToString(),
                        FechaApertura = Convert.ToDateTime(r["FechaApertura"]),
                        Resolucion = r["Resolucion"] != DBNull.Value ? r["Resolucion"].ToString() : null,
                        PorcentajeCliente = r["PorcentajeCliente"] != DBNull.Value ? Convert.ToDecimal(r["PorcentajeCliente"]) : (decimal?)null,
                        AdministradorId = r["AdministradorId"] != DBNull.Value ? Convert.ToInt32(r["AdministradorId"]) : (int?)null,
                        FechaResolucion = r["FechaResolucion"] != DBNull.Value ? Convert.ToDateTime(r["FechaResolucion"]) : (DateTime?)null,
                        DVH = r["DVH"].ToString(),
                        AbiertaPorUsername = DescifrarOpcional(r["AbiertaPor"]) ?? string.Empty,
                        AdministradorUsername = DescifrarOpcional(r["AdminUsername"]),
                        TituloServicio = r["Titulo"].ToString(),
                        ClienteUsername = DescifrarOpcional(r["Cliente"]) ?? string.Empty,
                        ArtistaUsername = DescifrarOpcional(r["Artista"]) ?? string.Empty,
                        MontoTotal = Convert.ToDecimal(r["MontoTotal"])
                    });
                }
            }

            return lista;
        }
    }
}