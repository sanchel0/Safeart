using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class ObraDAL
    {
        private const string Columnas =
            "ObraId, ArtistaId, Titulo, Descripcion, NombreArchivo, UrlArchivo, TipoArchivo, FechaCreacion, Activo, BajaPorModeracion, DVH";
        // Devuelve el ObraId generado
        public int Insert(ObraBE pObra)
        {
            string query = @"
                INSERT INTO Obra (ArtistaId, Titulo, Descripcion, NombreArchivo, UrlArchivo, TipoArchivo, FechaCreacion, Activo, DVH)
                VALUES (@ArtistaId, @Titulo, @Descripcion, @NombreArchivo, @UrlArchivo, @TipoArchivo, @FechaCreacion, @Activo, @DVH);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pObra.ArtistaId },
                new SqlParameter("@Titulo", SqlDbType.VarChar, 100) { Value = pObra.Titulo },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = (object)pObra.Descripcion ?? DBNull.Value },
                new SqlParameter("@NombreArchivo", SqlDbType.VarChar, 150) { Value = pObra.NombreArchivo },
                new SqlParameter("@UrlArchivo", SqlDbType.VarChar, 500) { Value = pObra.UrlArchivo },
                new SqlParameter("@TipoArchivo", SqlDbType.VarChar, 50) { Value = pObra.TipoArchivo },
                new SqlParameter("@FechaCreacion", SqlDbType.DateTime) { Value = pObra.FechaCreacion },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pObra.Activo },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = pObra.DVH ?? string.Empty }
            };

            // OJO: ExecuteScalar devuelve null si falla (no lanza excepcion)
            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(result);
        }

        // Solo modifica datos textuales; el archivo y Activo no se tocan
        public void Update(ObraBE pObra)
        {
            string query = @"
                UPDATE Obra
                SET Titulo = @Titulo,
                    Descripcion = @Descripcion
                WHERE ObraId = @ObraId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ObraId", SqlDbType.Int) { Value = pObra.ObraId },
                new SqlParameter("@Titulo", SqlDbType.VarChar, 100) { Value = pObra.Titulo },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = (object)pObra.Descripcion ?? DBNull.Value }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        // Baja lógica: Activo = 0
        public void Delete(int pId)
        {
            string query = "UPDATE Obra SET Activo = 0 WHERE ObraId = @ObraId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ObraId", SqlDbType.Int) { Value = pId }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        // Devuelve la obra aunque esté inactiva (la BLL decide qué hacer con eso)
        public ObraBE GetById(int pId)
        {
            string query = $"SELECT {Columnas} FROM Obra WHERE ObraId = @ObraId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ObraId", SqlDbType.Int) { Value = pId }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        // Solo obras activas del artista
        public List<ObraBE> GetByArtista(int pArtistaId)
        {
            string query = $"SELECT {Columnas} FROM Obra WHERE ArtistaId = @ArtistaId AND Activo = 1 ORDER BY FechaCreacion DESC;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pArtistaId }
            };

            return LeerLista(query, parameters);
        }

        // Solo obras activas
        public List<ObraBE> GetAll()
        {
            string query = $"SELECT {Columnas} FROM Obra WHERE Activo = 1 ORDER BY FechaCreacion DESC;";

            return LeerLista(query, null);
        }

        private List<ObraBE> LeerLista(string query, SqlParameter[] parameters)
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
                throw new ApplicationException("No se pudo ejecutar la consulta.", ex);
            }
        }

        // Todas las obras del artista, activas e inactivas
        public List<ObraBE> GetByArtistaTodas(int pArtistaId)
        {
            string query = $"SELECT {Columnas} FROM Obra WHERE ArtistaId = @ArtistaId ORDER BY FechaCreacion DESC;";
            SqlParameter[] parameters = { new SqlParameter("@ArtistaId", SqlDbType.Int) { Value = pArtistaId } };
            return LeerLista(query, parameters);
        }

        // Baja hecha por el admin
        public void DarDeBajaModeracion(int pId)
        {
            string query = "UPDATE Obra SET Activo = 0, BajaPorModeracion = 1 WHERE ObraId = @ObraId;";
            SqlParameter[] parameters = { new SqlParameter("@ObraId", SqlDbType.Int) { Value = pId } };
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        // Todas las obras (activas e inactivas) con el nombre del artista, para moderación
        // Solo obras activas con el nombre del artista, para moderación
        public List<ObraBE> GetAllParaModeracion()
        {
            string query = @"
                SELECT o.ObraId, o.ArtistaId, o.Titulo, o.Descripcion, o.NombreArchivo, o.UrlArchivo,
                       o.TipoArchivo, o.FechaCreacion, o.Activo, o.BajaPorModeracion, o.DVH,
                       u.Username AS NombreArtista
                FROM Obra o
                INNER JOIN Usuario u ON u.UsuarioId = o.ArtistaId
                ORDER BY o.FechaCreacion DESC;";

            return LeerLista(query, null);
        }

        public void Reactivar(int pId)
        {
            string query = "UPDATE Obra SET Activo = 1, BajaPorModeracion = 0 WHERE ObraId = @ObraId;";
            SqlParameter[] parameters = { new SqlParameter("@ObraId", SqlDbType.Int) { Value = pId } };
            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        private static bool TieneColumna(SqlDataReader reader, string nombre)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(nombre, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public List<ObraBE> ConvertToEntity(SqlDataReader reader)
        {
            List<ObraBE> obras = new List<ObraBE>();

            try
            {
                while (reader.Read())
                {
                    obras.Add(new ObraBE
                    {
                        ObraId = Convert.ToInt32(reader["ObraId"]),
                        ArtistaId = Convert.ToInt32(reader["ArtistaId"]),
                        Titulo = reader["Titulo"].ToString(),
                        Descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : null,
                        NombreArchivo = reader["NombreArchivo"].ToString(),
                        UrlArchivo = reader["UrlArchivo"].ToString(),
                        TipoArchivo = reader["TipoArchivo"].ToString(),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        Activo = Convert.ToBoolean(reader["Activo"]),
                        BajaPorModeracion = Convert.ToBoolean(reader["BajaPorModeracion"]),
                        DVH = reader["DVH"].ToString(),
                        NombreArtista = TieneColumna(reader, "NombreArtista") && reader["NombreArtista"] != DBNull.Value
    ? DesencriptarSeguro(reader["NombreArtista"].ToString())
    : null
                        // NombreArtista no existe en la tabla: se completa aparte si hace falta
                    });
                }

                return obras;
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

        private static string DesencriptarSeguro(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            try
            {
                return CryptoManager.Decrypt(valor);
            }
            catch (FormatException)
            {
                return valor;
            }
        }
    }
}