using BE;
using Services;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ComprobanteDAL
    {
        public ComprobanteBE GetPago(int pagoId)
        {
            string query = @"
                SELECT p.PagoId, p.UsuarioId, p.Monto, p.Fecha, p.Estado, p.MedioPago,
                       u.Nombre + ' ' + u.Apellido AS Titular,
                       ped.PedidoId, s.Titulo AS Servicio,
                       pl.Nombre AS NombrePlan, su.FechaInicio, su.FechaVencimiento
                FROM Pago p
                INNER JOIN Usuario u ON u.UsuarioId = p.UsuarioId
                LEFT JOIN Pedido ped ON ped.PagoId = p.PagoId
                LEFT JOIN Servicio s ON s.ServicioId = ped.ServicioId
                LEFT JOIN Suscripcion su ON su.PagoId = p.PagoId
                LEFT JOIN PlanSuscripcion pl ON pl.PlanSuscripcionId = su.PlanSuscripcionId
                WHERE p.PagoId = @Id;";

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", SqlDbType.Int) { Value = pagoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                if (!r.Read()) return null;

                bool esPedido = r["PedidoId"] != DBNull.Value;
                string detalle = null;
                if (!esPedido && r["FechaInicio"] != DBNull.Value)
                    detalle = "Vigencia: " + Convert.ToDateTime(r["FechaInicio"]).ToString("dd/MM/yyyy")
                            + " al " + Convert.ToDateTime(r["FechaVencimiento"]).ToString("dd/MM/yyyy");

                return new ComprobanteBE
                {
                    Tipo = TipoComprobante.Pago,
                    Numero = "PAG-" + pagoId.ToString("D5"),
                    Titulo = "Comprobante de Pago",
                    Fecha = Convert.ToDateTime(r["Fecha"]),
                    UsuarioDuenioId = Convert.ToInt32(r["UsuarioId"]),
                    EtiquetaParte = "Titular",
                    Parte = r["Titular"].ToString(),
                    EtiquetaConcepto = esPedido ? "Servicio" : "Plan",
                    Concepto = esPedido ? r["Servicio"].ToString()
                                        : (r["NombrePlan"] as string ?? "Servicio SafeArt"),
                    PedidoId = esPedido ? Convert.ToInt32(r["PedidoId"]) : (int?)null,
                    MedioPago = r["MedioPago"].ToString(),
                    Estado = r["Estado"].ToString(),
                    Detalle = detalle,
                    Monto = Convert.ToDecimal(r["Monto"])
                };
            }
        }

        private static string DescifrarOpcional(SqlDataReader r, string col)
        {
            if (r[col] == DBNull.Value) return null;
            string val = r[col].ToString();
            return string.IsNullOrWhiteSpace(val) ? null : CryptoManager.Decrypt(val);
        }

        // Liberacion -> LIQ (dueño: artista) | Reembolso -> REM (dueño: cliente) | otro (Comision) -> null
        public ComprobanteBE GetTransaccion(int transaccionId)
        {
            string query = @"
                SELECT t.TransaccionId, t.Tipo, t.Monto, t.Fecha, t.EscrowId,
                       ped.PedidoId, ped.ClienteId, ped.ArtistaId,
                       s.Titulo AS Servicio, c.Porcentaje,
                       cu.Nombre + ' ' + cu.Apellido AS Cliente,
                       au.Nombre + ' ' + au.Apellido AS Artista,
                       ISNULL((SELECT SUM(x.Monto) FROM Transaccion x
                               WHERE x.EscrowId = t.EscrowId AND x.Tipo = @Comision), 0) AS Comision,
                       pg.PagoId AS PagoOrigenId, pg.MedioPago AS MedioPagoOrigen, pg.Monto AS MontoPagado,
                       dfc.CuitCuil AS CuitCliente, dfc.RazonSocial AS RazonCliente,
                       dfa.CuitCuil AS CuitArtista, dfa.CbuAlias AS CbuArtista
                FROM Transaccion t
                INNER JOIN Escrow e ON e.EscrowId = t.EscrowId
                INNER JOIN Pedido ped ON ped.PedidoId = e.PedidoId
                INNER JOIN Servicio s ON s.ServicioId = ped.ServicioId
                INNER JOIN Usuario cu ON cu.UsuarioId = ped.ClienteId
                INNER JOIN Usuario au ON au.UsuarioId = ped.ArtistaId
                LEFT JOIN Comision c ON c.ComisionId = e.ComisionId
                LEFT JOIN Pago pg ON pg.PagoId = ped.PagoId
                LEFT JOIN DatosFiscales dfc ON dfc.UsuarioId = ped.ClienteId
                LEFT JOIN DatosFiscales dfa ON dfa.UsuarioId = ped.ArtistaId
                WHERE t.TransaccionId = @Id;";

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = transaccionId },
                new SqlParameter("@Comision", SqlDbType.VarChar, 30) { Value = TipoTransaccion.Comision }
            }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                if (!r.Read()) return null;

                string tipo = r["Tipo"].ToString();
                int pedidoId = Convert.ToInt32(r["PedidoId"]);
                int escrowId = Convert.ToInt32(r["EscrowId"]);
                decimal monto = Convert.ToDecimal(r["Monto"]);
                DateTime fecha = Convert.ToDateTime(r["Fecha"]);
                string servicio = r["Servicio"].ToString();

                if (tipo == TipoTransaccion.Liberacion)
                {
                    decimal comision = Convert.ToDecimal(r["Comision"]);
                    return new ComprobanteBE
                    {
                        Tipo = TipoComprobante.Liquidacion,
                        Numero = "LIQ-" + transaccionId.ToString("D5"),
                        Titulo = "Liquidación de Fondos (Cobro de Servicio)",
                        Fecha = fecha,
                        UsuarioDuenioId = Convert.ToInt32(r["ArtistaId"]),
                        EtiquetaParte = "Beneficiario (Artista)",
                        Parte = r["Artista"].ToString(),
                        CuitCuil = DescifrarOpcional(r, "CuitArtista"),
                        CbuAlias = DescifrarOpcional(r, "CbuArtista"),
                        EtiquetaConcepto = "Servicio",
                        Concepto = servicio,
                        PedidoId = pedidoId,
                        EscrowId = escrowId,
                        Estado = "Acreditado",
                        MontoBruto = monto + comision,
                        Comision = comision,
                        Porcentaje = r["Porcentaje"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["Porcentaje"]),
                        Monto = monto
                    };
                }

                if (tipo == TipoTransaccion.Reembolso)
                {
                    decimal pagado = r["MontoPagado"] == DBNull.Value ? 0m : Convert.ToDecimal(r["MontoPagado"]);
                    bool total = pagado > 0 && monto >= pagado;   // monto = neto reembolsado + IVA

                    string razonCliente = DescifrarOpcional(r, "RazonCliente");

                    return new ComprobanteBE
                    {
                        Tipo = TipoComprobante.Reembolso,
                        Numero = "REM-" + transaccionId.ToString("D5"),
                        Titulo = "Comprobante de Reembolso",
                        Fecha = fecha,
                        UsuarioDuenioId = Convert.ToInt32(r["ClienteId"]),
                        EtiquetaParte = "Cliente",
                        Parte = !string.IsNullOrWhiteSpace(razonCliente) ? razonCliente : r["Cliente"].ToString(),
                        CuitCuil = DescifrarOpcional(r, "CuitCliente"),
                        EtiquetaConcepto = "Servicio",
                        Concepto = servicio,
                        PedidoId = pedidoId,
                        EscrowId = escrowId,
                        PagoOrigenId = r["PagoOrigenId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PagoOrigenId"]),
                        MedioPago = r["MedioPagoOrigen"] as string,
                        TipoReembolso = total ? "Total" : "Parcial",
                        Estado = "Reembolsado",
                        Detalle = TranslationService.Translate("El importe fue devuelto al medio de pago original utilizado por el cliente."),
                        Monto = monto
                    };
                }

                return null; // Comision: no genera comprobante
            }
        }
    }
}