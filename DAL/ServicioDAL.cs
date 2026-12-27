using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class ServicioDAL
    {
        private const string Columnas =
            "ServicioId, ArtistaId, Categoria, Titulo, Descripcion, PrecioBase, TiempoEstimadoDias, Activo, FechaCreacion, DVH";

        // Devuelve el ServicioId generado
        public int Insert(ServicioBE pServicio)
        {
            string query = @"
                INSERT INTO Servicio (ArtistaId, Categoria, Titulo, Descripcion, PrecioBase, TiempoEstimadoDias, Activo, FechaCreacion, DVH)
                VALUES (@ArtistaId, @Categoria, @Titulo, @Descripcion, @PrecioBase, @TiempoEstimadoDias, @Activo, @FechaCreacion, @DVH);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pServicio.ArtistaId },
                new SqlParameter("@Categoria", SqlDbType.VarChar, 50) { Value = pServicio.Categoria },
                new SqlParameter("@Titulo", SqlDbType.VarChar, 100) { Value = pServicio.Titulo },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = pServicio.Descripcion },
                new SqlParameter("@PrecioBase", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pServicio.PrecioBase },
                new SqlParameter("@TiempoEstimadoDias", SqlDbType.Int) { Value = (object)pServicio.TiempoEstimadoDias ?? DBNull.Value },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pServicio.Activo },
                new SqlParameter("@FechaCreacion", SqlDbType.DateTime) { Value = pServicio.FechaCreacion },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = pServicio.DVH ?? string.Empty }
            };

            // OJO: ExecuteScalar devuelve null si falla (no lanza excepcion)
            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(result);
        }

        public void Update(ServicioBE pServicio)
        {
            string query = @"
                UPDATE Servicio
                SET Categoria = @Categoria,
                    Titulo = @Titulo,
                    Descripcion = @Descripcion,
                    PrecioBase = @PrecioBase,
                    TiempoEstimadoDias = @TiempoEstimadoDias,
                    Activo = @Activo
                WHERE ServicioId = @ServicioId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ServicioId", SqlDbType.Int) { Value = pServicio.ServicioId },
                new SqlParameter("@Categoria", SqlDbType.VarChar, 50) { Value = pServicio.Categoria },
                new SqlParameter("@Titulo", SqlDbType.VarChar, 100) { Value = pServicio.Titulo },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = pServicio.Descripcion },
                new SqlParameter("@PrecioBase", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pServicio.PrecioBase },
                new SqlParameter("@TiempoEstimadoDias", SqlDbType.Int) { Value = (object)pServicio.TiempoEstimadoDias ?? DBNull.Value },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pServicio.Activo }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public void Delete(int pId) // Baja logica: Activo = 0
        {
            string query = "UPDATE Servicio SET Activo = 0 WHERE ServicioId = @ServicioId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ServicioId", SqlDbType.Int) { Value = pId }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }
        public void Activar(int pId) // Baja logica: Activo = 0
        {
            string query = "UPDATE Servicio SET Activo = 1 WHERE ServicioId = @ServicioId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ServicioId", SqlDbType.Int) { Value = pId }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }
        public ServicioBE GetById(int pId)
        {
            string query = $"SELECT {Columnas} FROM Servicio WHERE ServicioId = @ServicioId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ServicioId", SqlDbType.Int) { Value = pId }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        public List<ServicioBE> GetByArtista(int pArtistaId)
        {
            string query = $"SELECT {Columnas} FROM Servicio WHERE ArtistaId = @ArtistaId ORDER BY FechaCreacion DESC;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pArtistaId }
            };

            return LeerLista(query, parameters);
        }

        public List<ServicioBE> GetAll()
        {
            string query = $"SELECT {Columnas} FROM Servicio ORDER BY FechaCreacion DESC;";

            return LeerLista(query, null);
        }

        // ===== Consultas publicas (lado Cliente) =====

        private const string SelectConArtista = @"
            SELECT s.ServicioId, s.ArtistaId, s.Categoria, s.Titulo, s.Descripcion, s.PrecioBase,
                   s.TiempoEstimadoDias, s.Activo, s.FechaCreacion, s.DVH,
                   u.Nombre + ' ' + u.Apellido AS NombreArtista
            FROM Servicio s
            INNER JOIN Usuario u ON u.UsuarioId = s.ArtistaId";

        public int ContarActivosByArtista(int pArtistaId)
        {
            string query = "SELECT COUNT(*) FROM Servicio WHERE ArtistaId = @ArtistaId AND Activo = 1;";

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, new SqlParameter[]
            {
        new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pArtistaId }
            });

            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(result);
        }
        // Busca solo servicios activos de artistas activos. Todos los filtros son opcionales (null = sin filtro).
        public List<ServicioBE> Buscar(string texto, string categoria, decimal? precioMin, decimal? precioMax)
        {
            string query = SelectConArtista + @"
                WHERE s.Activo = 1 AND u.Activo = 1
                  AND (@Texto IS NULL OR s.Titulo LIKE @Texto OR s.Descripcion LIKE @Texto)
                  AND (@Categoria IS NULL OR s.Categoria = @Categoria)
                  AND (@PrecioMin IS NULL OR s.PrecioBase >= @PrecioMin)
                  AND (@PrecioMax IS NULL OR s.PrecioBase <= @PrecioMax)
                ORDER BY s.FechaCreacion DESC;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Texto", SqlDbType.NVarChar, 150) { Value = string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : "%" + EscaparLike(texto.Trim()) + "%" },
                new SqlParameter("@Categoria", SqlDbType.VarChar, 50) { Value = string.IsNullOrWhiteSpace(categoria) ? (object)DBNull.Value : categoria },
                new SqlParameter("@PrecioMin", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = (object)precioMin ?? DBNull.Value },
                new SqlParameter("@PrecioMax", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = (object)precioMax ?? DBNull.Value }
            };

            return LeerLista(query, parameters);
        }

        // Detalle publico: solo si el servicio y el artista estan activos
        public ServicioBE GetDetalleById(int pId)
        {
            string query = SelectConArtista + @"
                WHERE s.ServicioId = @ServicioId AND s.Activo = 1 AND u.Activo = 1;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ServicioId", SqlDbType.Int) { Value = pId }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        // Servicios activos de un artista (perfil publico)
        public List<ServicioBE> GetActivosByArtista(int pArtistaId)
        {
            string query = $"SELECT {Columnas} FROM Servicio WHERE ArtistaId = @ArtistaId AND Activo = 1 ORDER BY FechaCreacion DESC;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pArtistaId }
            };

            return LeerLista(query, parameters);
        }

        // Escapa los comodines de LIKE para que el texto del usuario se busque literalmente
        private static string EscaparLike(string texto)
        {
            return texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private static bool TieneColumna(SqlDataReader reader, string nombre)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (string.Equals(reader.GetName(i), nombre, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private List<ServicioBE> LeerLista(string query, SqlParameter[] parameters)
        {
            try
            {
                // ExecuteReader devuelve null si falla la conexion/consulta
                using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
                {
                    if (reader == null)
                        throw new Exception("No se pudo ejecutar la consulta.");

                    return ConvertToEntity(reader);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("No se pudo ejecutar la consulta.");
            }
        }

        public List<ServicioBE> ConvertToEntity(SqlDataReader reader)
        {
            List<ServicioBE> servicios = new List<ServicioBE>();

            try
            {
                while (reader.Read())
                {
                    servicios.Add(new ServicioBE
                    {
                        ServicioId = Convert.ToInt32(reader["ServicioId"]),
                        ArtistaId = Convert.ToInt32(reader["ArtistaId"]),
                        Categoria = reader["Categoria"].ToString(),
                        Titulo = reader["Titulo"].ToString(),
                        Descripcion = reader["Descripcion"].ToString(),
                        PrecioBase = Convert.ToDecimal(reader["PrecioBase"]),
                        TiempoEstimadoDias = reader["TiempoEstimadoDias"] != DBNull.Value
                            ? Convert.ToInt32(reader["TiempoEstimadoDias"])
                            : (int?)null,
                        Activo = (bool)reader["Activo"],
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        DVH = reader["DVH"].ToString(),
                        NombreArtista = TieneColumna(reader, "NombreArtista") ? reader["NombreArtista"].ToString() : null
                    });
                }

                return servicios;
            }
            catch (Exception)
            {
                if (!reader.IsClosed)
                {
                    reader.Close();
                }
                throw new Exception("Error de conversion.");
            }
        }
    }
}
