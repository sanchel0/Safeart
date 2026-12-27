using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    // Consultas PUBLICAS de artistas (lado Cliente).
    // Solo carga datos publicos: nunca Dni, Correo, Password, etc.
    public class ArtistaDAL
    {
        // Un "artista visible" es un usuario activo con al menos un servicio activo o una obra publicada
        private const string FiltroArtistaVisible = @"
            u.Activo = 1
            AND (EXISTS (SELECT 1 FROM Servicio s WHERE s.ArtistaId = u.UsuarioId AND s.Activo = 1)
                 OR EXISTS (SELECT 1 FROM Obra o WHERE o.ArtistaId = u.UsuarioId))";

        // Busca por nombre, apellido, username o categoria (especialidad) de sus servicios. texto null = todos.
        public List<UsuarioBE> Buscar(string texto)
        {
            string query = @"
        SELECT u.UsuarioId, u.Nombre, u.Apellido, u.Username
        FROM Usuario u
        WHERE " + FiltroArtistaVisible + @"
        ORDER BY u.Apellido, u.Nombre;";

            List<UsuarioBE> todos = LeerLista(query, null);

            if (string.IsNullOrWhiteSpace(texto))
                return todos;

            string filtro = texto.Trim();

            // Si también buscás por categoría de servicio, podés mantener las otras condiciones en SQL
            // o traer las categorías activas del artista y filtrar en memoria.
            return todos.Where(u =>
                (!string.IsNullOrEmpty(u.Nombre) && u.Nombre.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (!string.IsNullOrEmpty(u.Apellido) && u.Apellido.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0) ||
                ($"{u.Nombre} {u.Apellido}".IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (!string.IsNullOrEmpty(u.Username) && u.Username.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();
        }
        /*public List<UsuarioBE> Buscar(string texto)
        {
            string query = @"
                SELECT u.UsuarioId, u.Nombre, u.Apellido, u.Username
                FROM Usuario u
                WHERE " + FiltroArtistaVisible + @"
                  AND (@Texto IS NULL
                       OR u.Nombre LIKE @Texto
                       OR u.Apellido LIKE @Texto
                       OR u.Nombre + ' ' + u.Apellido LIKE @Texto
                       OR u.Username LIKE @Texto
                       OR EXISTS (SELECT 1 FROM Servicio s2
                                  WHERE s2.ArtistaId = u.UsuarioId AND s2.Activo = 1 AND s2.Categoria LIKE @Texto))
                ORDER BY u.Apellido, u.Nombre;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Texto", SqlDbType.NVarChar, 150)
                {
                    Value = string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : "%" + EscaparLike(texto.Trim()) + "%"
                }
            };

            return LeerLista(query, parameters);
        }*/

        // Perfil publico de un artista. Devuelve null si no existe o no es un artista visible.
        public UsuarioBE GetPerfilPublico(int pArtistaId)
        {
            string query = @"
                SELECT u.UsuarioId, u.Nombre, u.Apellido, u.Username
                FROM Usuario u
                WHERE u.UsuarioId = @UsuarioId AND " + FiltroArtistaVisible + ";";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = pArtistaId }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        private static string EscaparLike(string texto)
        {
            return texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private List<UsuarioBE> LeerLista(string query, SqlParameter[] parameters)
        {
            List<UsuarioBE> artistas = new List<UsuarioBE>();

            try
            {
                // ExecuteReader devuelve null si falla la conexion/consulta
                using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
                {
                    if (reader == null)
                        throw new Exception("No se pudo ejecutar la consulta.");

                    while (reader.Read())
                    {
                        artistas.Add(new UsuarioBE
                        {
                            ID = Convert.ToInt32(reader["UsuarioId"]),
                            Nombre = reader["Nombre"].ToString(),
                            Apellido = reader["Apellido"].ToString(),
                            Username = CryptoManager.Decrypt(reader["Username"].ToString())
                        });
                    }
                }

                return artistas;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al consultar datos.", ex);
            }
        }
    }
}
