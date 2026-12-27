using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class PlanSuscripcionDAL
    {
        private const string Columnas = "PlanSuscripcionId, Nombre, Descripcion, PrecioMensual, Activo, DVH";

        // Devuelve el PlanSuscripcionId generado
        public int Insert(PlanSuscripcionBE pPlan)
        {
            string query = @"
                INSERT INTO PlanSuscripcion (Nombre, Descripcion, PrecioMensual, Activo, DVH)
                VALUES (@Nombre, @Descripcion, @PrecioMensual, @Activo, @DVH);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = pPlan.Nombre },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = (object)pPlan.Descripcion ?? DBNull.Value },
                new SqlParameter("@PrecioMensual", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pPlan.PrecioMensual },
                new SqlParameter("@Activo", SqlDbType.Bit) { Value = pPlan.Activo },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = pPlan.DVH ?? string.Empty }
            };

            // OJO: ExecuteScalar devuelve null si falla (no lanza excepcion)
            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            if (result == null || result == DBNull.Value)
                throw new Exception("Error al registrar el plan de suscripción en la base de datos.");

            return Convert.ToInt32(result);
        }

        // No modifica Activo: la desactivacion es una operacion aparte
        /*public void Update(PlanSuscripcionBE pPlan)
        {
            string query = @"
                UPDATE PlanSuscripcion
                SET Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    PrecioMensual = @PrecioMensual
                WHERE PlanSuscripcionId = @PlanSuscripcionId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanSuscripcionId", SqlDbType.Int) { Value = pPlan.PlanSuscripcionId },
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = pPlan.Nombre },
                new SqlParameter("@Descripcion", SqlDbType.NVarChar, 500) { Value = (object)pPlan.Descripcion ?? DBNull.Value },
                new SqlParameter("@PrecioMensual", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pPlan.PrecioMensual }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }*/
        public void Update(PlanSuscripcionBE pPlan)
        {
            string query = @"
                UPDATE PlanSuscripcion
                SET PrecioMensual = @PrecioMensual
                WHERE PlanSuscripcionId = @PlanSuscripcionId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanSuscripcionId", SqlDbType.Int) { Value = pPlan.PlanSuscripcionId },
                new SqlParameter("@PrecioMensual", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = pPlan.PrecioMensual }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }
        // Baja logica: Activo = 0. NO toca la tabla Suscripcion (las vigentes siguen hasta su vencimiento).
        public void Desactivar(int pId)
        {
            string query = "UPDATE PlanSuscripcion SET Activo = 0 WHERE PlanSuscripcionId = @PlanSuscripcionId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanSuscripcionId", SqlDbType.Int) { Value = pId }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public void Activar(int pId)
        {
            string query = "UPDATE PlanSuscripcion SET Activo = 1 WHERE PlanSuscripcionId = @PlanSuscripcionId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanSuscripcionId", SqlDbType.Int) { Value = pId }
            };

            ConnectionDB.ExecuteNonQuery(query, CommandType.Text, parameters);
        }

        public PlanSuscripcionBE GetById(int pId)
        {
            string query = $"SELECT {Columnas} FROM PlanSuscripcion WHERE PlanSuscripcionId = @PlanSuscripcionId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanSuscripcionId", SqlDbType.Int) { Value = pId }
            };

            return LeerLista(query, parameters).FirstOrDefault();
        }

        // Todos los planes (activos e inactivos): activos primero
        public List<PlanSuscripcionBE> GetAll()
        {
            string query = $"SELECT {Columnas} FROM PlanSuscripcion ORDER BY Activo DESC, PrecioMensual ASC;";

            return LeerLista(query, null);
        }

        // Planes disponibles para nuevas contrataciones (lo usara el lado Artista)
        public List<PlanSuscripcionBE> GetActivos()
        {
            string query = $"SELECT {Columnas} FROM PlanSuscripcion WHERE Activo = 1 ORDER BY PrecioMensual ASC;";

            return LeerLista(query, null);
        }

        // ¿Existe otro plan con el mismo nombre? (pExcluirId = 0 en el alta)
        public bool ExisteNombre(string pNombre, int pExcluirId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM PlanSuscripcion
                WHERE Nombre = @Nombre AND PlanSuscripcionId <> @ExcluirId;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 100) { Value = pNombre },
                new SqlParameter("@ExcluirId", SqlDbType.Int) { Value = pExcluirId }
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);

            // Si fallo la consulta no se puede asumir "no existe": se corta la operacion
            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(result) > 0;
        }

        public int ContarActivos()
        {
            string query = "SELECT COUNT(*) FROM PlanSuscripcion WHERE Activo = 1;";

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, null);

            if (result == null || result == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(result);
        }

        private List<PlanSuscripcionBE> LeerLista(string query, SqlParameter[] parameters)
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

        public List<PlanSuscripcionBE> ConvertToEntity(SqlDataReader reader)
        {
            List<PlanSuscripcionBE> planes = new List<PlanSuscripcionBE>();

            try
            {
                while (reader.Read())
                {
                    planes.Add(new PlanSuscripcionBE
                    {
                        PlanSuscripcionId = Convert.ToInt32(reader["PlanSuscripcionId"]),
                        Nombre = reader["Nombre"].ToString(),
                        Descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : null,
                        PrecioMensual = Convert.ToDecimal(reader["PrecioMensual"]),
                        Activo = (bool)reader["Activo"],
                        DVH = reader["DVH"].ToString()
                    });
                }

                return planes;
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
