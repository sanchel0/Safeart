using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class FinanzasDAL
    {
        // Dinero del cliente retenido en Escrow
        public decimal GetFondosEnCustodia(int clienteId)
        {
            string query = @"
                SELECT ISNULL(SUM(e.MontoRetenido), 0)
                FROM Escrow e
                INNER JOIN Pedido p ON p.PedidoId = e.PedidoId
                WHERE p.ClienteId = @U AND e.Estado = @Retenido;";

            object r = ConnectionDB.ExecuteScalar(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@U", SqlDbType.Int) { Value = clienteId },
                new SqlParameter("@Retenido", SqlDbType.VarChar, 30) { Value = EstadoEscrow.Retenido }
            });

            if (r == null || r == DBNull.Value) throw new Exception("No se pudo ejecutar la consulta.");
            return Convert.ToDecimal(r);
        }

        private static int? IdNulo(SqlDataReader r, string col)
        {
            return r[col] == DBNull.Value ? (int?)null : Convert.ToInt32(r[col]);
        }

        // Cliente: pagos (negativos) + reembolsos (positivos), de Pago y de Transaccion
        public List<MovimientoFinancieroBE> GetMovimientosCliente(int clienteId, DateTime? desde, DateTime? hasta)
        {
            var ps = new List<SqlParameter>
            {
                new SqlParameter("@U", SqlDbType.Int) { Value = clienteId },
                new SqlParameter("@Aprobado", SqlDbType.VarChar, 20) { Value = EstadoPago.Aprobado },
                new SqlParameter("@Reembolso", SqlDbType.VarChar, 30) { Value = TipoTransaccion.Reembolso }
            };
            string rango = Rango("m.Fecha", desde, hasta, ps);

            /*string query = @"
                SELECT m.Fecha, m.PedidoId, m.Concepto, m.MedioPago, m.Monto, m.Tipo FROM (
                    SELECT p.Fecha, ped.PedidoId, s.Titulo AS Concepto, p.MedioPago, -p.Monto AS Monto, "
                        + (int)TipoMovimientoFinanciero.PagoPedido + @" AS Tipo
                    FROM Pago p
                    INNER JOIN Pedido ped ON ped.PagoId = p.PagoId
                    INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                    WHERE ped.ClienteId = @U AND p.Estado = @Aprobado
                    UNION ALL
                    SELECT t.Fecha, ped.PedidoId, s.Titulo, '', t.Monto, "
                        + (int)TipoMovimientoFinanciero.ReembolsoPedido + @"
                    FROM Transaccion t
                    INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
                    INNER JOIN Pedido ped ON ped.PedidoId = e.PedidoId
                    INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                    WHERE ped.ClienteId = @U AND t.Tipo = @Reembolso
                ) m WHERE 1 = 1 " + rango + " ORDER BY m.Fecha DESC;";*/
            string query = @"
                SELECT m.Fecha, m.PedidoId, m.Concepto, m.MedioPago, m.Monto, m.Tipo, m.PagoId, m.TransaccionId FROM (
                    SELECT p.Fecha, ped.PedidoId, s.Titulo AS Concepto, p.MedioPago, -p.Monto AS Monto, "
                        + (int)TipoMovimientoFinanciero.PagoPedido + @" AS Tipo,
                        p.PagoId AS PagoId, CAST(NULL AS INT) AS TransaccionId
                    FROM Pago p
                    INNER JOIN Pedido ped ON ped.PagoId = p.PagoId
                    INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                    WHERE ped.ClienteId = @U AND p.Estado = @Aprobado
                    UNION ALL
                    SELECT t.Fecha, ped.PedidoId, s.Titulo, '', t.Monto, "
                        + (int)TipoMovimientoFinanciero.ReembolsoPedido + @",
                        CAST(NULL AS INT), t.TransaccionId
                    FROM Transaccion t
                    INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
                    INNER JOIN Pedido ped ON ped.PedidoId = e.PedidoId
                    INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                    WHERE ped.ClienteId = @U AND t.Tipo = @Reembolso
                ) m WHERE 1 = 1 " + rango + " ORDER BY m.Fecha DESC;";

            return Leer(query, ps, r => new MovimientoFinancieroBE
            {
                Fecha = Convert.ToDateTime(r["Fecha"]),
                PedidoId = Convert.ToInt32(r["PedidoId"]),
                Concepto = r["Concepto"].ToString(),
                MedioPago = r["MedioPago"].ToString(),
                Monto = Convert.ToDecimal(r["Monto"]),
                Tipo = (TipoMovimientoFinanciero)Convert.ToInt32(r["Tipo"]),
                PagoId = IdNulo(r, "PagoId"),
                TransaccionId = IdNulo(r, "TransaccionId")
            });
        }

        // Artista: lo que se le liberó (Liberacion) y la comisión descontada de ese mismo Escrow
        public List<MovimientoFinancieroBE> GetIngresosArtista(int artistaId, DateTime? desde, DateTime? hasta)
        {
            var ps = new List<SqlParameter>
            {
                new SqlParameter("@U", SqlDbType.Int) { Value = artistaId },
                new SqlParameter("@Liberacion", SqlDbType.VarChar, 30) { Value = TipoTransaccion.Liberacion },
                new SqlParameter("@Comision", SqlDbType.VarChar, 30) { Value = TipoTransaccion.Comision }
            };
            string rango = Rango("t.Fecha", desde, hasta, ps);

            string query = @"
                SELECT t.TransaccionId, t.Fecha, ped.PedidoId, s.Titulo AS Concepto, t.Monto AS Neto,
                       ISNULL((SELECT SUM(c.Monto) FROM Transaccion c
                               WHERE c.EscrowId = t.EscrowId AND c.Tipo = @Comision), 0) AS Comision
                FROM Transaccion t
                INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
                INNER JOIN Pedido ped ON ped.PedidoId = e.PedidoId
                INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                WHERE ped.ArtistaId = @U AND t.Tipo = @Liberacion " + rango + " ORDER BY t.Fecha DESC;";

            return Leer(query, ps, r =>
            {
                decimal neto = Convert.ToDecimal(r["Neto"]);
                decimal comision = Convert.ToDecimal(r["Comision"]);
                return new MovimientoFinancieroBE
                {
                    TransaccionId = IdNulo(r, "TransaccionId"),
                    Fecha = Convert.ToDateTime(r["Fecha"]),
                    PedidoId = Convert.ToInt32(r["PedidoId"]),
                    Concepto = r["Concepto"].ToString(),
                    Monto = neto,
                    Comision = comision,
                    MontoBruto = neto + comision,
                    Tipo = TipoMovimientoFinanciero.LiberacionEscrow
                };
            });
        }

        // Pagos de suscripción del usuario (egresos, monto negativo)
        public List<MovimientoFinancieroBE> GetPagosSuscripcion(int usuarioId, DateTime? desde, DateTime? hasta)
        {
            var ps = new List<SqlParameter> { new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId } };
            string rango = Rango("p.Fecha", desde, hasta, ps);

            string query = @"
                SELECT p.PagoId, p.Fecha, pl.Nombre, p.MedioPago, p.Monto, su.FechaInicio, su.FechaVencimiento
                FROM Suscripcion su
                INNER JOIN Pago p ON p.PagoId = su.PagoId
                INNER JOIN PlanSuscripcion pl ON pl.PlanSuscripcionId = su.PlanSuscripcionId
                WHERE su.UsuarioId = @U " + rango + " ORDER BY p.Fecha DESC;";

            return Leer(query, ps, r => new MovimientoFinancieroBE
            {
                PagoId = IdNulo(r, "PagoId"),
                Fecha = Convert.ToDateTime(r["Fecha"]),
                Concepto = r["Nombre"].ToString(),
                MedioPago = r["MedioPago"].ToString(),
                Monto = -Convert.ToDecimal(r["Monto"]),
                VigenteDesde = Convert.ToDateTime(r["FechaInicio"]),
                VigenteHasta = Convert.ToDateTime(r["FechaVencimiento"]),
                Tipo = TipoMovimientoFinanciero.PagoSuscripcion
            });
        }

        private static string Rango(string columna, DateTime? desde, DateTime? hasta, List<SqlParameter> ps)
        {
            string s = "";
            if (desde.HasValue)
            {
                s += " AND " + columna + " >= @Desde";
                ps.Add(new SqlParameter("@Desde", SqlDbType.DateTime) { Value = desde.Value.Date });
            }
            if (hasta.HasValue)
            {
                s += " AND " + columna + " < @Hasta";
                ps.Add(new SqlParameter("@Hasta", SqlDbType.DateTime) { Value = hasta.Value.Date.AddDays(1) });
            }
            return s;
        }

        private static List<MovimientoFinancieroBE> Leer(string query, List<SqlParameter> ps,
            Func<SqlDataReader, MovimientoFinancieroBE> mapa)
        {
            var lista = new List<MovimientoFinancieroBE>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, ps.ToArray()))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                while (r.Read()) lista.Add(mapa(r));
            }

            return lista;
        }

        public List<IngresoPlataformaBE> GetIngresosPlataforma(DateTime? desde, DateTime? hasta, string tipo)
        {
            var ps = new List<SqlParameter>
    {
        new SqlParameter("@Aprobado", SqlDbType.VarChar, 20) { Value = EstadoPago.Aprobado },
        new SqlParameter("@Comision", SqlDbType.VarChar, 30) { Value = TipoTransaccion.Comision }
    };
            string rango = Rango("m.Fecha", desde, hasta, ps);

            if (!string.IsNullOrEmpty(tipo))
            {
                rango += " AND m.Tipo = @TipoIng";
                ps.Add(new SqlParameter("@TipoIng", SqlDbType.VarChar, 20) { Value = tipo });
            }

            string query = @"
        SELECT m.Fecha, m.Tipo, m.Detalle, m.Usuario, m.PedidoId, m.Monto FROM (
            SELECT p.Fecha, '" + TipoIngresoPlataforma.Suscripcion + @"' AS Tipo, pl.Nombre AS Detalle,
                   u.Username AS Usuario, CAST(NULL AS INT) AS PedidoId, su.PrecioContratado AS Monto
            FROM Suscripcion su
            INNER JOIN Pago p ON p.PagoId = su.PagoId
            INNER JOIN PlanSuscripcion pl ON pl.PlanSuscripcionId = su.PlanSuscripcionId
            INNER JOIN Usuario u ON u.UsuarioId = su.UsuarioId
            WHERE p.Estado = @Aprobado
              AND NOT EXISTS (SELECT 1 FROM ReembolsoSuscripcion rs
                              WHERE rs.SuscripcionId = su.SuscripcionId)
            UNION ALL
            SELECT t.Fecha, '" + TipoIngresoPlataforma.Comision + @"', s.Titulo,
                   au.Username, ped.PedidoId, t.Monto
            FROM Transaccion t
            INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
            INNER JOIN Pedido ped ON ped.PedidoId = e.PedidoId
            INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
            INNER JOIN Usuario au ON au.UsuarioId = ped.ArtistaId
            WHERE t.Tipo = @Comision
        ) m WHERE 1 = 1 " + rango + " ORDER BY m.Fecha DESC;";

            var lista = new List<IngresoPlataformaBE>();
            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, ps.ToArray()))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                while (r.Read())
                {
                    lista.Add(new IngresoPlataformaBE
                    {
                        Fecha = Convert.ToDateTime(r["Fecha"]),
                        Tipo = r["Tipo"].ToString(),
                        Detalle = r["Detalle"].ToString(),
                        Usuario = r["Usuario"] != DBNull.Value ? CryptoManager.Decrypt(r["Usuario"].ToString()) : string.Empty,
                        PedidoId = IdNulo(r, "PedidoId"),
                        Monto = Convert.ToDecimal(r["Monto"])
                    });
                }
            }
            return lista;
        }
    }
}