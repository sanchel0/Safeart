using BE;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ComisionDAL
    {
        // Obtiene la comisión activa actual utilizando ConnectionDB.ExecuteReader
        public ComisionBE GetActiva()
        {
            string query = "SELECT TOP 1 ComisionId, Porcentaje, FechaDesde, FechaHasta, Activa, DVH FROM Comision WHERE Activa = 1 ORDER BY FechaDesde DESC";

            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, null))
            {
                if (reader != null && reader.Read())
                {
                    return new ComisionBE
                    {
                        ComisionId = reader.GetInt32(0),
                        Porcentaje = reader.GetDecimal(1),
                        FechaDesde = reader.GetDateTime(2),
                        FechaHasta = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                        Activa = reader.GetBoolean(4),
                        DVH = reader.GetString(5)
                    };
                }
            }
            return null;
        }

        // Desactiva todas las comisiones activas actuales usando ConnectionDB.ExecuteNonQuery
        public void DesactivarActuales(TransaccionDB tx)//TransaccionDB tx NO SE USA.
        {
            string query = "UPDATE Comision SET Activa = 0, FechaHasta = @FechaHoy WHERE Activa = 1";
            SqlParameter[] ps =
            {
                new SqlParameter("@FechaHoy", SqlDbType.DateTime) { Value = DateTime.Now }
            };

            // Si prefieres usar tu ConnectionDB estática directamente:
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, ps);
        }

        // Inserta una nueva comisión y devuelve su ID generado usando ConnectionDB.ExecuteScalar
        public int Insert(decimal porcentaje, DateTime fechaDesde)
        {
            string query = @"
                INSERT INTO Comision (Porcentaje, FechaDesde, FechaHasta, Activa, DVH)
                VALUES (@Porcentaje, @FechaDesde, NULL, 1, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@Porcentaje", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = porcentaje },
                new SqlParameter("@FechaDesde", SqlDbType.DateTime) { Value = fechaDesde },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = string.Empty }
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, ps);
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}