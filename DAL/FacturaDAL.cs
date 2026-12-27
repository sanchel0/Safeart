using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class FacturaDAL
    {
        private const string Columnas =
            "FacturaId, PagoId, UsuarioId, PedidoId, SuscripcionId, Fecha, Tipo, PuntoVenta, Numero, Detalle, " +
            "AlicuotaIva, Neto, Iva, Total, RazonSocial, CuitCuil, CondicionIVA, Cae";

        // Dentro de la transacción del pago. Devuelve el FacturaId.
        public int Insert(FacturaBE f, TransaccionDB tx)
        {
            string query = @"
                DECLARE @Numero INT = (SELECT ISNULL(MAX(Numero), 0) + 1
                                       FROM Factura WITH (UPDLOCK, HOLDLOCK)
                                       WHERE PuntoVenta = @PuntoVenta AND Tipo = @Tipo);

                INSERT INTO Factura (PagoId, UsuarioId, PedidoId, SuscripcionId, Fecha, Tipo, PuntoVenta, Numero,
                                     Detalle, AlicuotaIva, Neto, Iva, Total, RazonSocial, CuitCuil, CondicionIVA, Cae)
                VALUES (@PagoId, @UsuarioId, @PedidoId, @SuscripcionId, @Fecha, @Tipo, @PuntoVenta, @Numero,
                        @Detalle, @Alicuota, @Neto, @Iva, @Total, @Razon, @Cuit, @CondIva, @Cae);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@PagoId", SqlDbType.Int) { Value = f.PagoId },
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = f.UsuarioId },
                new SqlParameter("@PedidoId", SqlDbType.Int) { Value = (object)f.PedidoId ?? DBNull.Value },
                new SqlParameter("@SuscripcionId", SqlDbType.Int) { Value = (object)f.SuscripcionId ?? DBNull.Value },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = f.Fecha },
                new SqlParameter("@Tipo", SqlDbType.Char, 1) { Value = f.Tipo },
                new SqlParameter("@PuntoVenta", SqlDbType.Char, 4) { Value = f.PuntoVenta },
                new SqlParameter("@Detalle", SqlDbType.VarChar, 200) { Value = f.Detalle },
                new SqlParameter("@Alicuota", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = f.AlicuotaIva },
                new SqlParameter("@Neto", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = f.Neto },
                new SqlParameter("@Iva", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = f.Iva },
                new SqlParameter("@Total", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = f.Total },
                new SqlParameter("@Razon", SqlDbType.VarChar, 150) { Value = f.RazonSocial },
                new SqlParameter("@Cuit", SqlDbType.Char, 11) { Value = f.CuitCuil },
                new SqlParameter("@CondIva", SqlDbType.VarChar, 30) { Value = f.CondicionIVA },
                new SqlParameter("@Cae", SqlDbType.Char, 14) { Value = f.Cae }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        public FacturaBE GetByPago(int pagoId)
        {
            string query = $"SELECT {Columnas} FROM Factura WHERE PagoId = @PagoId;";
            var p = new[] { new SqlParameter("@PagoId", SqlDbType.Int) { Value = pagoId } };

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, p))
            {
                if (!r.Read()) return null;
                return new FacturaBE
                {
                    FacturaId = r.GetInt32(0),
                    PagoId = r.GetInt32(1),
                    UsuarioId = r.GetInt32(2),
                    PedidoId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
                    SuscripcionId = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                    Fecha = r.GetDateTime(5),
                    Tipo = r.GetString(6),
                    PuntoVenta = r.GetString(7).Trim(),
                    Numero = r.GetInt32(8),
                    Detalle = r.GetString(9),
                    AlicuotaIva = r.GetDecimal(10),
                    Neto = r.GetDecimal(11),
                    Iva = r.GetDecimal(12),
                    Total = r.GetDecimal(13),
                    RazonSocial = r.GetString(14),
                    CuitCuil = r.GetString(15).Trim(),
                    CondicionIVA = r.GetString(16),
                    Cae = r.GetString(17).Trim()
                };
            }
        }
    }
}
