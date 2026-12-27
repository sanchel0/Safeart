using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Services;

namespace DAL
{
    public class EventoDAL : IEntidadDAL<Evento>
    {
        public string Insert(Evento entity)
        {
            string query = @"INSERT INTO Eventos (Username, Fecha, Hora, Modulo, Operacion, Criticidad)
                    VALUES (@Username, @Fecha, @Hora, @Modulo, @Operacion, @Criticidad);
                    SELECT SCOPE_IDENTITY();";

            SqlParameter[] parametersEventos = new SqlParameter[]
            {
                new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(entity.Usuario.Username) },
                new SqlParameter("@Fecha", entity.Fecha),
                new SqlParameter("@Hora", entity.Hora.ToString(@"hh\:mm\:ss")),
                new SqlParameter("@Modulo", entity.Modulo.ToString()),
                new SqlParameter("@Operacion", SqlDbType.NVarChar, 200) { Value = entity.Operacion },
                new SqlParameter("@Criticidad", entity.Criticidad.ToString()),
            };

            /*object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parametersEventos);
            return result?.ToString() ?? string.Empty;*/
            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parametersEventos);
            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo registrar el evento en la bitácora.");
            return result.ToString();
        }

        // Mueve a HistorialBitacora los eventos con más de 30 días. Devuelve cuántos movió.
        public int ArchivarAntiguos()
        {
            object r = ConnectionDB.ExecuteScalar("SP_ArchivarEventos", CommandType.StoredProcedure);
            return r == null ? 0 : Convert.ToInt32(r);
        }

        // UNION (no UNION ALL) elimina duplicados entre ambas tablas
        public List<string> GetOperaciones()
        {
            string query = @"SELECT Operacion FROM Eventos
                             UNION
                             SELECT Operacion FROM HistorialBitacora";
            List<string> operaciones = new List<string>();
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text))
            {
                if (reader == null) return operaciones;
                while (reader.Read())
                {
                    operaciones.Add(reader["Operacion"].ToString());
                }
            }
            return operaciones;
        }

        public List<string> GetModulos()
        {
            string query = @"SELECT Modulo FROM Eventos
                             UNION
                             SELECT Modulo FROM HistorialBitacora";
            List<string> modulos = new List<string>();
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text))
            {
                if (reader == null) return modulos;
                while (reader.Read())
                {
                    modulos.Add(reader["Modulo"].ToString());
                }
            }
            return modulos;
        }

        [DebuggerStepThrough]
        public List<Evento> GetEventosFiltrados(string username, DateTime? fechaInicio, DateTime? fechaFin, string modulo, string operacion, string criticidad)
        {
            string commandText = "SP_ConsultarEventos";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(username))
            {
                parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 254)
                {
                    Value = CryptoManager.Encrypt(username)
                });
            }

            if (fechaInicio.HasValue)
            {
                parameters.Add(new SqlParameter("@FechaInicio", SqlDbType.Date) { Value = fechaInicio.Value });
            }

            if (fechaFin.HasValue)
            {
                parameters.Add(new SqlParameter("@FechaFin", SqlDbType.Date) { Value = fechaFin.Value });
            }

            if (!string.IsNullOrEmpty(modulo))
            {
                parameters.Add(new SqlParameter("@Modulo", SqlDbType.NVarChar, 50) { Value = modulo });
            }

            if (!string.IsNullOrEmpty(operacion))
            {
                parameters.Add(new SqlParameter("@Operacion", SqlDbType.NVarChar, 200) { Value = operacion });
            }

            if (!string.IsNullOrEmpty(criticidad))
            {
                parameters.Add(new SqlParameter("@Criticidad", SqlDbType.NVarChar, 20) { Value = criticidad });
            }

            List<Evento> eventos = new List<Evento>();

            using (SqlDataReader reader = ConnectionDB.ExecuteReader(commandText, CommandType.StoredProcedure, parameters.ToArray()))
            {
                if (reader == null)
                    throw new Exception("No se pudo ejecutar la consulta.");

                eventos = ConvertToEntity(reader);
            }

            return eventos;
        }

        public Evento GetById(string eventoId)
        {
            if (!int.TryParse(eventoId, out int id))
                throw new ArgumentException("El ID del evento debe ser un número entero válido.", nameof(eventoId));

            string query = @"SELECT * FROM Eventos WHERE EventoID = @EventoID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@EventoID", SqlDbType.Int) { Value = id }
            };

            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                if (reader != null && reader.Read())
                    return Mapear(reader);
            }

            return null;
        }

        [DebuggerStepThrough]
        public List<Evento> ConvertToEntity(SqlDataReader reader)
        {
            List<Evento> eventos = new List<Evento>();

            while (reader.Read())
                eventos.Add(Mapear(reader));

            return eventos;
        }

        // Convierte la fila actual del reader en un Evento
        private static Evento Mapear(SqlDataReader reader)
        {
            string usernamePlano = DesencriptarUsernameSeguro(reader["Username"]?.ToString());
            UsuarioBE usuario = new UsuarioDAL().GetByUsername(usernamePlano) ?? new UsuarioBE(usernamePlano);

            //UsuarioBE usuario = new UsuarioDAL().GetByUsername(reader["Username"].ToString());

            Modulo modulo = ParsearModuloSeguro(reader["Modulo"]?.ToString());
            //Operacion operacion = (Operacion)Enum.Parse(typeof(Operacion), reader["Operacion"].ToString());
            Criticidad criticidad = ParsearCriticidadSegura(reader["Criticidad"]?.ToString());

            string operacion = reader["Operacion"].ToString();   // texto libre, sin Enum.Parse

            Evento evento = new Evento(usuario, modulo, operacion, criticidad);

            if (TieneColumna(reader, "EventoID") && reader["EventoID"] != DBNull.Value)
            {
                evento.EventoId = Convert.ToInt32(reader["EventoID"]);
            }

            evento.Fecha = Convert.ToDateTime(reader["Fecha"]).Date;
            evento.Hora = DateTime.Today.Add((TimeSpan)reader["Hora"]);

            return evento;
        }

        private static Criticidad ParsearCriticidadSegura(string valor)
        {
            if (!string.IsNullOrWhiteSpace(valor) &&
                Enum.TryParse(valor.Trim(), ignoreCase: true, out Criticidad criticidad))
            {
                return criticidad;
            }

            return Criticidad.Media;
        }

        private static Modulo ParsearModuloSeguro(string valor)
        {
            if (!string.IsNullOrWhiteSpace(valor) &&
                Enum.TryParse(valor.Trim(), ignoreCase: true, out Modulo modulo))
            {
                return modulo;
            }

            return Modulo.None;
        }

        private static string DesencriptarUsernameSeguro(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return string.Empty;

            try
            {
                return CryptoManager.Decrypt(valor);
            }
            catch (FormatException)
            {
                // Si no está en Base-64 (por ejemplo, carga manual o prueba), devuelve el texto tal cual
                return valor;
            }
        }

        // Devuelve los EventoID de un usuario en Eventos o HistorialBitacora
        public List<int> GetIdsPorUsername(string tabla, string username)
        {
            // Lista blanca: el nombre de tabla no puede ir como parámetro
            if (tabla != "Eventos" && tabla != "HistorialBitacora")
                throw new ArgumentException("Tabla inválida.", nameof(tabla));

            string query = $"SELECT EventoID FROM {tabla} WHERE Username = @Username";
            SqlParameter[] parameters =
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 254) { Value = CryptoManager.Encrypt(username) }
                };

            var ids = new List<int>();
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                if (reader == null) throw new Exception("No se pudo ejecutar la consulta.");
                while (reader.Read())
                    ids.Add(Convert.ToInt32(reader["EventoID"]));
            }
            return ids;
        }

        private static bool TieneColumna(SqlDataReader reader, string nombreColumna)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(nombreColumna, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
        /*private static Evento Mapear(SqlDataReader reader)
        {
            UsuarioBE usuario = new UsuarioDAL().GetByUsername(reader["Username"].ToString());

            Modulo modulo = (Modulo)Enum.Parse(typeof(Modulo), reader["Modulo"].ToString());
            Operacion operacion = (Operacion)Enum.Parse(typeof(Operacion), reader["Operacion"].ToString());
            Criticidad criticidad = (Criticidad)Enum.Parse(typeof(Criticidad), reader["Criticidad"].ToString());

            Evento evento = new Evento(usuario, modulo, operacion, criticidad);

            evento.Fecha = Convert.ToDateTime(reader["Fecha"]).Date;
            evento.Hora = DateTime.Today.Add((TimeSpan)reader["Hora"]);

            return evento;
        }*/
    }
}
