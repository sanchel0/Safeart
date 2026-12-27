using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ReembolsoSuscripcionDAL
    {
        public int Insert(int suscripcionId, DateTime fecha, TransaccionDB tx)
        {
            // El monto sale del Pago original: reembolso del 100%
            return Convert.ToInt32(tx.ExecuteScalar(@"
                INSERT INTO ReembolsoSuscripcion (SuscripcionId, Monto, Fecha, DVH)
                SELECT s.SuscripcionId, p.Monto, @Fecha, ''
                FROM Suscripcion s INNER JOIN Pago p ON p.PagoId = s.PagoId
                WHERE s.SuscripcionId = @Id;
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = suscripcionId },
                    new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = fecha }
                }));
        }

        public decimal GetMontoPagado(int pagoId)
        {
            object r = ConnectionDB.ExecuteScalar("SELECT Monto FROM Pago WHERE PagoId = @Id;", CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", SqlDbType.Int) { Value = pagoId } });
            if (r == null || r == DBNull.Value) throw new Exception("No se pudo consultar el pago.");
            return Convert.ToDecimal(r);
        }

        private const string Select = @"
            SELECT r.ReembolsoId, r.Monto, r.Fecha, s.FechaInicio, s.FechaVencimiento,
                   p.PagoId, p.UsuarioId, p.MedioPago, pl.Nombre AS NombrePlan,
                   u.Nombre + ' ' + u.Apellido AS Titular, df.CuitCuil, df.RazonSocial
            FROM ReembolsoSuscripcion r
            INNER JOIN Suscripcion s ON s.SuscripcionId = r.SuscripcionId
            INNER JOIN Pago p ON p.PagoId = s.PagoId
            INNER JOIN PlanSuscripcion pl ON pl.PlanSuscripcionId = s.PlanSuscripcionId
            INNER JOIN Usuario u ON u.UsuarioId = p.UsuarioId
            LEFT JOIN DatosFiscales df ON df.UsuarioId = p.UsuarioId ";

        public List<MovimientoFinancieroBE> GetByUsuario(int usuarioId)
        {
            var lista = new List<MovimientoFinancieroBE>();
            using (SqlDataReader r = ConnectionDB.ExecuteReader(Select + "WHERE p.UsuarioId = @U;", CommandType.Text,
                new SqlParameter[] { new SqlParameter("@U", SqlDbType.Int) { Value = usuarioId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                while (r.Read())
                {
                    lista.Add(new MovimientoFinancieroBE
                    {
                        ReembolsoId = Convert.ToInt32(r["ReembolsoId"]),
                        Fecha = Convert.ToDateTime(r["Fecha"]),
                        Concepto = r["NombrePlan"].ToString(),
                        VigenteDesde = Convert.ToDateTime(r["FechaInicio"]),
                        VigenteHasta = Convert.ToDateTime(r["FechaVencimiento"]),
                        MedioPago = r["MedioPago"].ToString(),
                        Monto = Convert.ToDecimal(r["Monto"])   // positivo: entra dinero
                    });
                }
            }
            return lista;
        }

        private static string DescifrarOpcional(SqlDataReader r, string col)
        {
            if (r[col] == DBNull.Value) return null;
            string val = r[col].ToString();
            return string.IsNullOrWhiteSpace(val) ? null : CryptoManager.Decrypt(val);
        }

        public ComprobanteBE GetComprobante(int reembolsoId)
        {
            using (SqlDataReader r = ConnectionDB.ExecuteReader(Select + "WHERE r.ReembolsoId = @Id;", CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", SqlDbType.Int) { Value = reembolsoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");
                if (!r.Read()) return null;

                string razonSocial = DescifrarOpcional(r, "RazonSocial");

                return new ComprobanteBE
                {
                    Tipo = TipoComprobante.Reembolso,
                    Numero = "RSU-" + reembolsoId.ToString("D5"),
                    Titulo = "Comprobante de Reembolso",
                    Fecha = Convert.ToDateTime(r["Fecha"]),
                    UsuarioDuenioId = Convert.ToInt32(r["UsuarioId"]),
                    EtiquetaParte = TranslationService.Translate("Titular"),
                    Parte = !string.IsNullOrWhiteSpace(razonSocial) ? razonSocial : r["Titular"].ToString(),
                    CuitCuil = DescifrarOpcional(r, "CuitCuil"),
                    EtiquetaConcepto = "Plan",
                    Concepto = r["NombrePlan"].ToString(),
                    PagoOrigenId = Convert.ToInt32(r["PagoId"]),
                    MedioPago = r["MedioPago"].ToString(),
                    TipoReembolso = "Total",
                    Estado = "Reembolsado",
                    Detalle = TranslationService.Translate("El importe fue devuelto al medio de pago original por arrepentimiento de la suscripción."),
                    Monto = Convert.ToDecimal(r["Monto"])
                };
            }
        }
    }
}