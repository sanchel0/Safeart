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
    [DebuggerStepThrough]
    public class DigitoVerificadorDAL
    {
        public string[] GetTableNames()
        {
            return new string[]
            {
                "Archivo", "Comision", "Disputa", "Escrow", "Eventos", "HistorialBitacora",
                "IntercambioArchivo", "Obra", "Pago", "Pedido", "Permisos", "PermisosPermisos",
                "PlanSuscripcion", "Servicio", "Suscripcion", "ReembolsoSuscripcion", "Transaccion", "Usuario", "DatosFiscales", "Factura"
            }.OrderBy(t => t).ToArray(); // Se ordena alfabéticamente antes de procesar
        }

        private readonly Dictionary<string, (string pkName, Type pkType)> primaryKeyMapSimple = new Dictionary<string, (string, Type)>()
        {
            { "Archivo",            ("ArchivoId", typeof(int)) },
            { "Comision",           ("ComisionId", typeof(int)) },
            { "Disputa",            ("DisputaId", typeof(int)) },
            { "Escrow",             ("EscrowId", typeof(int)) },
            { "Eventos",            ("EventoID", typeof(int)) },
            { "HistorialBitacora",  ("EventoID", typeof(int)) },
            { "IntercambioArchivo", ("IntercambioArchivoId", typeof(int)) },
            { "Obra",               ("ObraId", typeof(int)) },
            { "Pago",               ("PagoId", typeof(int)) },
            { "Pedido",             ("PedidoId", typeof(int)) },
            { "Permisos",           ("Codigo", typeof(int)) },
            { "PlanSuscripcion",    ("PlanSuscripcionId", typeof(int)) },
            { "Servicio",           ("ServicioId", typeof(int)) },
            { "Suscripcion",        ("SuscripcionId", typeof(int)) },
            { "ReembolsoSuscripcion", ("ReembolsoId", typeof(int)) },
            { "Transaccion",        ("TransaccionId", typeof(int)) },
            { "Factura",            ("FacturaId", typeof(int)) },
            { "DatosFiscales",            ("UsuarioId", typeof(int)) },
            { "Usuario",            ("UsuarioId", typeof(int)) }
        };

        private readonly Dictionary<string, (string[] pkNames, Type[] pkTypes)> primaryKeyMapComposite = new Dictionary<string, (string[], Type[])>()
        {
            { "PermisosPermisos", (new[] { "PermisoPadreCod", "PermisoHijoCod" }, new[] { typeof(int), typeof(int) }) }
        };

        public string ObtenerClave(string tabla, string[] fila)
        {
            // PermisosPermisos tiene PK compuesta
            return tabla == "PermisosPermisos" ? fila[0] + "|" + fila[1] : fila[0];
        }

        private static string Comprimir(List<string> claves)
        {
            if (claves.Any(c => c.Contains("|")))
                return string.Join(",", claves);

            var ids = claves.Select(int.Parse).OrderBy(i => i).ToList();
            var partes = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                int inicio = ids[i];
                while (i + 1 < ids.Count && ids[i + 1] == ids[i] + 1) i++;
                partes.Add(inicio == ids[i] ? inicio.ToString() : inicio + "-" + ids[i]);
            }
            return string.Join(",", partes);
        }

        private static List<string> Expandir(string texto)
        {
            var claves = new List<string>();
            foreach (var parte in texto.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var r = parte.Split('-');
                if (r.Length == 1)
                    claves.Add(parte);
                else
                    for (int i = int.Parse(r[0]); i <= int.Parse(r[1]); i++)
                        claves.Add(i.ToString());
            }
            return claves;
        }

        public bool DatabaseExists(string dbName = "SafeArtDB")
        {
            string masterConnStr = $"Data Source={Environment.MachineName};Initial Catalog=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
            string query = "SELECT DB_ID(@DbName)";

            using (SqlConnection conn = new SqlConnection(masterConnStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@DbName", SqlDbType.NVarChar, 128).Value = dbName;
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value;
            }
        }

        public bool TableExists(string tableName)
        {
            string query = "SELECT OBJECT_ID(@t, 'U')";
            SqlParameter[] parameters = { new SqlParameter("@t", "dbo." + tableName) };

            using (var reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                return reader.Read() && !reader.IsDBNull(0);
            }
        }

        public List<string[]> GetTableData(string tableName)
        {
            string query = $"SELECT * FROM {tableName}";
            var tableData = new List<string[]>();

            using (var reader = ConnectionDB.ExecuteReader(query, CommandType.Text))
            {
                while (reader.Read())
                {
                    var row = new string[reader.FieldCount];
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        //row[i] = reader[i].ToString();
                        row[i] = reader.IsDBNull(i) ? string.Empty : reader[i].ToString().Trim();
                    }
                    tableData.Add(row);
                }
            }

            return tableData;
        }

        public void DeleteAllDVs()
        {
            string commandText = "DELETE FROM DigitosVerificadores";
            ConnectionDB.ExecuteNonQuery(commandText, CommandType.Text, null);
        }

        public DigitoVerificadorBE GetStoredDVForTable(string tableName)
        {
            string query = "SELECT DVV, CantidadRegistros FROM DigitosVerificadores WHERE Tabla = @TableName";
            SqlParameter[] parameters = { new SqlParameter("@TableName", tableName) };

            using (var reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                if (!reader.Read()) return null;

                List<string> claves = null;
                try
                {
                    string valor = reader["CantidadRegistros"].ToString().Trim();
                    claves = Expandir(valor == "" ? "" : CryptoManager.Decrypt(valor));
                }
                catch (Exception) { } // alguien alteró el valor: queda null

                return new DigitoVerificadorBE(tableName, reader["DVV"].ToString(), claves?.Count ?? 0)
                {
                    Registros = claves
                };
            }
        }

        public string[] GetDataFromTableById(string tabla, string id)
        {
            if (!GetTableNames().Contains(tabla))
                throw new ArgumentException("Tabla no permitida.");

            if (!primaryKeyMapSimple.ContainsKey(tabla))
                throw new ArgumentException("Tabla no permitida.");

            var (pk, pkType) = primaryKeyMapSimple[tabla];

            object idParamValue;
            try
            {
                if (pkType == typeof(int))
                    idParamValue = int.Parse(id);
                else
                    idParamValue = id;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"El Id '{id}' no es válido para el tipo {pkType.Name}", ex);
            }

            string sql = $"SELECT * FROM [{tabla}] WHERE {pk} = @id";

            SqlParameter[] parameters = {
                new SqlParameter("@id", idParamValue)
            };

            using (var reader = ConnectionDB.ExecuteReader(sql, CommandType.Text, parameters))
            {
                if (reader == null || !reader.HasRows)
                    throw new Exception($"No se encontró registro con Id {id} en la tabla {tabla}");

                reader.Read();

                string[] fila = new string[reader.FieldCount];
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    fila[i] = reader.IsDBNull(i) ? string.Empty : reader[i].ToString().Trim();
                }

                return fila;
            }
        }

        public string[] GetDataFromTableById(string tabla, Dictionary<string, string> ids)
        {
            if (!primaryKeyMapComposite.ContainsKey(tabla))
                throw new ArgumentException("Tabla no permitida.");

            var (pkNames, pkTypes) = primaryKeyMapComposite[tabla];

            if (pkNames.Length != ids.Count)
                throw new ArgumentException("Número de claves primarias incorrecto.");

            var parameters = new List<SqlParameter>();
            var conditions = new List<string>();

            for (int i = 0; i < pkNames.Length; i++)
            {
                string pk = pkNames[i];
                Type type = pkTypes[i];

                if (!ids.ContainsKey(pk))
                    throw new ArgumentException($"Falta el valor para la clave primaria {pk}");

                object parsedValue;

                if (type == typeof(int))
                    parsedValue = int.Parse(ids[pk]);
                else
                    parsedValue = ids[pk];

                parameters.Add(new SqlParameter($"@{pk}", parsedValue));
                conditions.Add($"{pk} = @{pk}");
            }

            string sql = $"SELECT * FROM [{tabla}] WHERE {string.Join(" AND ", conditions)}";

            using (var reader = ConnectionDB.ExecuteReader(sql, CommandType.Text, parameters.ToArray()))
            {
                if (reader == null || !reader.HasRows)
                    throw new Exception("Registro no encontrado.");

                reader.Read();

                string[] fila = new string[reader.FieldCount];
                for (int i = 0; i < reader.FieldCount; i++)
                    fila[i] = reader.IsDBNull(i) ? "" : reader[i].ToString().Trim();

                return fila;
            }
        }

        public void UpdateDVHForRow(string tableName, string[] fila, string dvh)
        {
            if (primaryKeyMapSimple.ContainsKey(tableName))
            {
                string id = fila[0];
                UpdateDVH(tableName, id, dvh);
            }
            else if (primaryKeyMapComposite.ContainsKey(tableName))
            {
                var (pkNames, _) = primaryKeyMapComposite[tableName];
                var ids = new Dictionary<string, string>();
                for (int i = 0; i < pkNames.Length; i++)
                {
                    ids[pkNames[i]] = fila[i];
                }
                UpdateDVH(tableName, ids, dvh);
            }
            else
            {
                throw new Exception($"Tabla {tableName} no registrada en primaryKeyMap.");
            }
        }

        public void UpdateDVH(string tabla, string id, string dvh)
        {
            if (!GetTableNames().Contains(tabla))
                throw new ArgumentException("Tabla no permitida.");

            if (!primaryKeyMapSimple.ContainsKey(tabla))
                throw new ArgumentException("Tabla no permitida.");

            var (pk, pkType) = primaryKeyMapSimple[tabla];

            object idParamValue;
            try
            {
                if (pkType == typeof(int))
                    idParamValue = int.Parse(id);
                else
                    idParamValue = id;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"El Id '{id}' no es válido para el tipo {pkType.Name}", ex);
            }

            string sql = $"UPDATE [{tabla}] SET DVH = @dvh WHERE {pk} = @id";

            SqlParameter[] parameters = {
                new SqlParameter("@dvh", dvh),
                new SqlParameter("@id", idParamValue)
            };

            int filasAfectadas = ConnectionDB.ExecuteNonQuery(sql, CommandType.Text, parameters);
            if (filasAfectadas == 0)
                throw new Exception($"No se encontró registro con Id {id} en la tabla {tabla} para actualizar DVH.");
        }

        public void UpdateDVH(string tabla, Dictionary<string, string> ids, string dvh)
        {
            if (!GetTableNames().Contains(tabla))
                throw new ArgumentException("Tabla no permitida.");

            if (!primaryKeyMapComposite.ContainsKey(tabla))
                throw new ArgumentException("Tabla no permitida.");

            var (pkNames, pkTypes) = primaryKeyMapComposite[tabla];

            if (pkNames.Length != ids.Count)
                throw new ArgumentException("Número de claves primarias incorrecto.");

            var parameters = new List<SqlParameter>();
            var conditions = new List<string>();

            for (int i = 0; i < pkNames.Length; i++)
            {
                string pk = pkNames[i];
                Type type = pkTypes[i];

                if (!ids.ContainsKey(pk))
                    throw new ArgumentException($"Falta el valor para la clave primaria {pk}");

                object parsedValue;

                if (type == typeof(int))
                    parsedValue = int.Parse(ids[pk]);
                else
                    parsedValue = ids[pk];

                parameters.Add(new SqlParameter($"@{pk}", parsedValue));
                conditions.Add($"{pk} = @{pk}");
            }

            parameters.Add(new SqlParameter("@dvh", dvh));

            string sql = $"UPDATE [{tabla}] SET DVH = @dvh WHERE {string.Join(" AND ", conditions)}";

            int filasAfectadas = ConnectionDB.ExecuteNonQuery(sql, CommandType.Text, parameters.ToArray());
            if (filasAfectadas == 0)
                throw new Exception($"No se encontró el registro especificado en {tabla} para actualizar el DVH.");
        }

        public List<string> GetDVHsFromTable(string tabla)
        {
            string query = $"SELECT DVH FROM {tabla}"; // o el campo que tenga el DVH en esa tabla
            var dvhs = new List<string>();

            using (var reader = ConnectionDB.ExecuteReader(query, CommandType.Text))
            {
                while (reader.Read())
                {
                    dvhs.Add(reader["DVH"].ToString());
                }
            }
            return dvhs;
        }

        public void UpdateDVV(string tabla, string dvv)
        {
            var claves = GetTableData(tabla).Select(f => ObtenerClave(tabla, f)).ToList();
            string texto = Comprimir(claves);
            string guardado = texto == "" ? "" : CryptoManager.Encrypt(texto); // Encrypt no acepta vacío

            string sql = @"UPDATE DigitosVerificadores SET DVV = @dvv, CantidadRegistros = @registros WHERE Tabla = @tabla;
                   IF @@ROWCOUNT = 0
                       INSERT INTO DigitosVerificadores (Tabla, DVV, CantidadRegistros)
                       VALUES (@tabla, @dvv, @registros);";

            SqlParameter[] parameters = {
        new SqlParameter("@tabla", tabla),
        new SqlParameter("@dvv", dvv),
        new SqlParameter("@registros", SqlDbType.VarChar, -1) { Value = guardado }
    };
            ConnectionDB.ExecuteNonQuery(sql, CommandType.Text, parameters);
        }
    }
}
