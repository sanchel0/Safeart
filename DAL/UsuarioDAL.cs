using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services;

namespace DAL
{
    public class UsuarioDAL : IEntidadDAL<UsuarioBE>
    {
        private const string Columnas = "UsuarioId, Nombre, Apellido, Correo, Username, Password, Rol, Bloqueo, Activo, Idioma, Intentos";

        public void Insert(UsuarioBE pUsuario)
        {
            string query = @"
                INSERT INTO Usuario (Nombre, Apellido, Correo, Rol, Username, Password, Bloqueo, Activo, Idioma, Intentos)
                VALUES (@Nombre, @Apellido, @Correo, @Rol, @Username, @Password, @Bloqueo, @Activo, @Idioma, @Intentos);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 50) { Value = pUsuario.Nombre },
                new SqlParameter("@Apellido", SqlDbType.NVarChar, 100) { Value = pUsuario.Apellido },
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsuario.Correo) },
                new SqlParameter("@Rol", SqlDbType.Int) { Value = pUsuario.Rol.Codigo },
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsuario.Username) },
                new SqlParameter("@Password", SqlDbType.NVarChar, 64) { Value = pUsuario.Password },
                new SqlParameter("@Bloqueo", SqlDbType.Bit) { Value = pUsuario.Bloqueo },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pUsuario.Activo },
                new SqlParameter("@Idioma", SqlDbType.VarChar, 2) { Value = pUsuario.Idioma.ToString() },
                new SqlParameter("@Intentos", SqlDbType.Int) { Value = pUsuario.Intentos }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public UsuarioBE GetByUsername(string username)
        {
            string query = $"SELECT {Columnas} FROM Usuario WHERE Username = @Username;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        // La clave de busqueda ahora es el Username
        public UsuarioBE GetById(string pUsername)
        {
            return GetByUsername(pUsername);
        }

        // El correo debe venir en el mismo formato en que esta guardado (cifrado)
        public UsuarioBE GetByCorreo(string correo)
        {
            string query = $"SELECT {Columnas} FROM Usuario WHERE Correo = @Correo;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(correo) }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        public List<UsuarioBE> GetAll()
        {
            string query = $"SELECT {Columnas} FROM Usuario;";

            try
            {
                return LeerLista(query, null);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("No se pudo ejecutar la consulta.");
            }
        }

        // Se identifica por UsuarioId, asi se puede modificar el Username
        public void Update(UsuarioBE pUsuario)
        {
            string query = @"
                UPDATE Usuario
                SET Nombre = @Nombre,
                    Apellido = @Apellido,
                    Correo = @Correo,
                    Rol = @Rol,
                    Username = @Username,
                    Password = @Password,
                    Bloqueo = @Bloqueo,
                    Activo = @Activo,
                    Idioma = @Idioma,
                    Intentos = @Intentos
                WHERE UsuarioId = @UsuarioId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = pUsuario.ID },
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 50) { Value = pUsuario.Nombre },
                new SqlParameter("@Apellido", SqlDbType.NVarChar, 100) { Value = pUsuario.Apellido },
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsuario.Correo) },
                new SqlParameter("@Rol", SqlDbType.Int) { Value = pUsuario.Rol.Codigo },
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsuario.Username) },
                new SqlParameter("@Password", SqlDbType.NVarChar, 64) { Value = pUsuario.Password },
                new SqlParameter("@Bloqueo", SqlDbType.Bit) { Value = pUsuario.Bloqueo },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pUsuario.Activo },
                new SqlParameter("@Idioma", SqlDbType.VarChar, 2) { Value = pUsuario.Idioma.ToString() },
                new SqlParameter("@Intentos", SqlDbType.Int) { Value = pUsuario.Intentos }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        // Desactivar (baja logica) por Username
        public void Delete(string pUsername)
        {
            string query = "UPDATE Usuario SET Activo = 0 WHERE Username = @Username;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsername) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public void Block(string pUsername)
        {
            string query = "UPDATE Usuario SET Bloqueo = 1 WHERE Username = @Username;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(pUsername) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public bool Validate(string username, string nombre, string correo)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM Usuario 
                WHERE 
                    Username = @Username AND 
                    Nombre = @Nombre AND 
                    Correo = @Correo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) },
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = nombre },
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(correo) }
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            int count = result != null ? Convert.ToInt32(result) : 0;

            return count > 0;
        }

        public void ChangePassword(string correo, string nuevaPassword)
        {
            string query = "UPDATE Usuario SET Password = @Password WHERE Correo = @Correo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = nuevaPassword },
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(correo) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public int IncrementarIntentos(string username)
        {
            string query = @"
                UPDATE Usuario 
                SET Intentos = ISNULL(Intentos, 0) + 1 
                WHERE Username = @Username;

                SELECT Intentos 
                FROM Usuario 
                WHERE Username = @Username;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) }
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            return 0;
        }

        public void ResetearIntentos(string username)
        {
            string query = "UPDATE Usuario SET Intentos = 0 WHERE Username = @Username";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public bool VerificarCorreoExiste(string correo)
        {
            string query = "SELECT COUNT(*) FROM Usuario WHERE Correo = @Correo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(correo) }
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);
            int count = result != null ? Convert.ToInt32(result) : 0;

            return count > 0;
        }

        public void ActualizarPasswordYDesbloquear(string correo, string nuevaPasswordHash)
        {
            string query = @"
                UPDATE Usuario 
                SET Password = @Password, 
                    Intentos = 0, 
                    Bloqueo = 0 
                WHERE Correo = @Correo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Password", SqlDbType.NVarChar, 100) { Value = nuevaPasswordHash },
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(correo) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        private List<UsuarioBE> LeerLista(string query, SqlParameter[] parameters)
        {
            // ExecuteReader devuelve null si falla la conexion/consulta
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                if (reader == null)
                    throw new Exception("No se pudo ejecutar la consulta.");

                return ConvertToEntity(reader);
            }
        }

        public UsuarioBE GetByUsuarioId(int id)
        {
            string query = $"SELECT {Columnas} FROM Usuario WHERE UsuarioId = @UsuarioId;";
            SqlParameter[] parameters = { new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = id } };
            return LeerLista(query, parameters).FirstOrDefault();
        }

        public void ActualizarCorreoPorUsername(string username, string nuevoCorreo)
        {
            string query = @"
                UPDATE Usuario
                SET Correo = @Correo
                WHERE Username = @Username;";

                    SqlParameter[] parameters =
                    {
                new SqlParameter("@Correo", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(nuevoCorreo ?? string.Empty) },
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public List<UsuarioBE> ConvertToEntity(SqlDataReader reader)
        {
            PermisoDAL permisoDAL = new PermisoDAL();
            List<UsuarioBE> usuarios = new List<UsuarioBE>();

            try
            {
                while (reader.Read())
                {
                    int rolCodigo = reader.GetInt32(reader.GetOrdinal("Rol"));
                    PermisoCompuesto rol = permisoDAL.GetById(rolCodigo);

                    Language idioma;
                    Enum.TryParse(reader["Idioma"].ToString(), out idioma);

                    UsuarioBE usuario = new UsuarioBE
                    {
                        ID = Convert.ToInt32(reader["UsuarioId"]),
                        Nombre = reader["Nombre"].ToString(),
                        Apellido = reader["Apellido"].ToString(),
                        Correo = CryptoManager.Decrypt(reader["Correo"].ToString()),
                        Idioma = idioma,
                        Rol = rol,
                        Username = CryptoManager.Decrypt(reader["Username"].ToString()),
                        Password = reader["Password"].ToString(),
                        Bloqueo = (bool)reader["Bloqueo"],
                        Activo = (bool)reader["Activo"],
                        Intentos = reader["Intentos"] != DBNull.Value ? Convert.ToInt32(reader["Intentos"]) : 0,
                    };

                    usuarios.Add(usuario);
                }

                return usuarios;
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