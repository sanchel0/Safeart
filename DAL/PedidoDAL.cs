using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class PedidoDAL
    {
        // 1. Insertar un nuevo pedido (al solicitar)
        public int Insert(PedidoBE p)
        {
            string query = @"INSERT INTO Pedido (PagoId, ServicioId, ClienteId, ArtistaId, FechaCreacion, Descripcion, Etapa, Estado, MontoTotal, DVH)
                             VALUES (@PagoId, @ServicioId, @ClienteId, @ArtistaId, @FechaCreacion, @Descripcion, @Etapa, @Estado, @MontoTotal, @DVH);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parameters = {
                new SqlParameter("@PagoId", (object)p.PagoId ?? DBNull.Value),
                new SqlParameter("@ServicioId", p.ServicioId),
                new SqlParameter("@ClienteId", p.ClienteId),
                new SqlParameter("@ArtistaId", p.ArtistaId),
                new SqlParameter("@FechaCreacion", p.FechaCreacion),
                new SqlParameter("@Descripcion", p.Descripcion),
                new SqlParameter("@Etapa", p.Etapa),
                new SqlParameter("@Estado", p.Estado),
                new SqlParameter("@MontoTotal", p.MontoTotal),
                new SqlParameter("@DVH", p.DVH)
            };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);
            return Convert.ToInt32(result);
        }

        // 2. Obtener un pedido por ID con sus respectivos nombres (JOIN)
        public PedidoBE GetById(int pedidoId)
        {
            string query = @"SELECT p.*, s.Titulo AS TituloServicio, s.Categoria AS CategoriaServicio, 
                                    c.Username AS ClienteUsername, a.Username AS ArtistaUsername
                             FROM Pedido p
                             INNER JOIN Servicio s ON p.ServicioId = s.ServicioId
                             INNER JOIN Usuario c ON p.ClienteId = c.UsuarioId
                             INNER JOIN Usuario a ON p.ArtistaId = a.UsuarioId
                             WHERE p.PedidoId = @PedidoId";

            SqlParameter[] parameters = { new SqlParameter("@PedidoId", pedidoId) };

            DataTable dt = new DataTable();
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(query, CommandType.Text, parameters))
            {
                if (reader != null) dt.Load(reader);
            }

            if (dt.Rows.Count == 0) return null;
            return MapearPedido(dt.Rows[0]);
        }

        // 3. Paginación y filtrado inteligente para MisPedidos.aspx
        public List<PedidoBE> GetPaginado(int usuarioId, string vista, DateTime? desde, DateTime? hasta, int pagina, int tamano, out int total)
        {
            total = 0;
            var lista = new List<PedidoBE>();

            string filtroEstado = "";
            if (vista == VistaPedido.EnCurso)
            {
                filtroEstado = "AND p.Estado IN ('PendienteAceptacion', 'PendientePago', 'EnProgreso', 'EnEvaluacion', 'EnCorreccion', 'EnDisputa')";
            }
            else if (vista == VistaPedido.Historial)
            {
                filtroEstado = "AND p.Estado IN ('Rechazado', 'Finalizado', 'Cancelado', 'CerradoPorMediacion') " +
                               "AND p.FechaCreacion >= ISNULL(@Desde, '1900-01-01') AND p.FechaCreacion <= ISNULL(@Hasta, '9999-12-31')";
            }
            else // Todos
            {
                filtroEstado = "AND (p.Estado IN ('PendienteAceptacion', 'PendientePago', 'EnProgreso', 'EnEvaluacion', 'EnCorreccion', 'EnDisputa') " +
                               "OR (p.Estado IN ('Rechazado', 'Finalizado', 'Cancelado', 'CerradoPorMediacion') " +
                               "AND p.FechaCreacion >= ISNULL(@Desde, '1900-01-01') AND p.FechaCreacion <= ISNULL(@Hasta, '9999-12-31')))";
            }

            string queryCount = $@"SELECT COUNT(1) FROM Pedido p 
                                   WHERE (p.ClienteId = @UsuarioId OR p.ArtistaId = @UsuarioId) {filtroEstado}";

            SqlParameter[] countParams = {
                new SqlParameter("@UsuarioId", usuarioId),
                new SqlParameter("@Desde", (object)desde ?? DBNull.Value),
                new SqlParameter("@Hasta", (object)hasta ?? DBNull.Value)
            };

            object countResult = ConnectionDB.ExecuteScalar(queryCount, CommandType.Text, countParams);
            if (countResult != null) total = Convert.ToInt32(countResult);

            string queryPaginada = $@";WITH CTE AS (
                                SELECT p.*, s.Titulo AS TituloServicio, s.Categoria AS CategoriaServicio, 
                                       c.Username AS ClienteUsername, a.Username AS ArtistaUsername,
                                       ROW_NUMBER() OVER (ORDER BY p.FechaCreacion DESC) as RowNum
                                FROM Pedido p
                                INNER JOIN Servicio s ON p.ServicioId = s.ServicioId
                                INNER JOIN Usuario c ON p.ClienteId = c.UsuarioId
                                INNER JOIN Usuario a ON p.ArtistaId = a.UsuarioId
                                WHERE (p.ClienteId = @UsuarioId OR p.ArtistaId = @UsuarioId) {filtroEstado}
                             )
                             SELECT * FROM CTE 
                             WHERE RowNum BETWEEN (@Pagina * @Tamano) + 1 AND (@Pagina + 1) * @Tamano";

            SqlParameter[] pageParams = {
                new SqlParameter("@UsuarioId", usuarioId),
                new SqlParameter("@Desde", (object)desde ?? DBNull.Value),
                new SqlParameter("@Hasta", (object)hasta ?? DBNull.Value),
                new SqlParameter("@Pagina", pagina),
                new SqlParameter("@Tamano", tamano)
            };

            DataTable dt = new DataTable();
            using (SqlDataReader reader = ConnectionDB.ExecuteReader(queryPaginada, CommandType.Text, pageParams))
            {
                if (reader != null) dt.Load(reader);
            }

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(MapearPedido(row));
            }

            return lista;
        }

        // 4. UPDATE condicional de Estado (Soporta TransaccionDB)
        public bool CambiarEstado(int pedidoId, string estadoEsperado, string estadoNuevo, TransaccionDB tx)
        {
            string query = @"UPDATE Pedido SET Estado = @EstadoNuevo, 
                                              FechaCierre = CASE WHEN @EstadoNuevo IN ('Rechazado', 'Finalizado', 'Cancelado', 'CerradoPorMediacion') THEN GETDATE() ELSE FechaCierre END
                             WHERE PedidoId = @PedidoId AND Estado = @EstadoEsperado";

            SqlParameter[] parameters = {
                new SqlParameter("@PedidoId", pedidoId),
                new SqlParameter("@EstadoEsperado", estadoEsperado),
                new SqlParameter("@EstadoNuevo", estadoNuevo)
            };

            int filas = tx.ExecuteNonQuery(query, parameters);
            return filas > 0;
        }

        // 5. Actualizar la etapa del pedido (Soporta TransaccionDB)
        public void ActualizarEtapa(int pedidoId, string nuevaEtapa, TransaccionDB tx)
        {
            string query = "UPDATE Pedido SET Etapa = @Etapa WHERE PedidoId = @PedidoId";
            SqlParameter[] parameters = {
                new SqlParameter("@PedidoId", pedidoId),
                new SqlParameter("@Etapa", nuevaEtapa)
            };
            tx.ExecuteNonQuery(query, parameters);
        }

        // 6. Registrar la calificación del cliente
        public bool Calificar(int pedidoId, int estrellas)
        {
            string query = @"UPDATE Pedido SET Calificacion = @C
                     WHERE PedidoId = @Id AND Estado = @Estado AND Calificacion IS NULL;";

            return ConnectionDB.ExecuteNonQuery(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = pedidoId },
                new SqlParameter("@C", SqlDbType.TinyInt) { Value = (byte)estrellas },
                new SqlParameter("@Estado", SqlDbType.VarChar, 30) { Value = EstadoPedido.Finalizado }
            }) == 1;
        }

        public bool ExistePedidoEnCursoPorServicio(int servicioId)
        {
            string query = @"
        SELECT COUNT(1)
        FROM Pedido
        WHERE ServicioId = @ServicioId
          AND Estado IN ('PendienteAceptacion', 'PendientePago', 'EnProgreso', 'EnEvaluacion', 'EnCorreccion', 'EnDisputa')";

            SqlParameter[] parameters = {
        new SqlParameter("@ServicioId", SqlDbType.Int) { Value = servicioId }
    };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);
            int cantidad = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            return cantidad > 0;
        }

        public bool ExistePedidoEnCursoPorUsuario(int usuarioId)
        {
            string query = @"
        SELECT COUNT(1)
        FROM Pedido
        WHERE (ClienteId = @UsuarioId OR ArtistaId = @UsuarioId)
          AND Estado IN ('PendienteAceptacion', 'PendientePago', 'EnProgreso', 'EnEvaluacion', 'EnCorreccion', 'EnDisputa')";

            SqlParameter[] parameters = {
        new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = usuarioId }
    };

            object result = ConnectionDB.ExecuteScalar(query, CommandType.Text, parameters);
            int cantidad = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            return cantidad > 0;
        }

        private string DescifrarUsername(DataRow row, string col)
        {
            if (row[col] == DBNull.Value) return string.Empty;
            string val = row[col].ToString();
            return string.IsNullOrWhiteSpace(val) ? string.Empty : CryptoManager.Decrypt(val);
        }

        // Método auxiliar privado para mapear DataRow a PedidoBE
        private PedidoBE MapearPedido(DataRow row)
        {
            return new PedidoBE
            {
                PedidoId = Convert.ToInt32(row["PedidoId"]),
                PagoId = row["PagoId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["PagoId"]),
                ServicioId = Convert.ToInt32(row["ServicioId"]),
                ClienteId = Convert.ToInt32(row["ClienteId"]),
                ArtistaId = Convert.ToInt32(row["ArtistaId"]),
                FechaCreacion = Convert.ToDateTime(row["FechaCreacion"]),
                Descripcion = row["Descripcion"].ToString(),
                Etapa = row["Etapa"].ToString(),
                Estado = row["Estado"].ToString(),
                MontoTotal = Convert.ToDecimal(row["MontoTotal"]),
                Calificacion = row["Calificacion"] == DBNull.Value ? (byte?)null : Convert.ToByte(row["Calificacion"]),
                FechaCierre = row["FechaCierre"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["FechaCierre"]),
                DVH = row["DVH"].ToString(),
                TituloServicio = row["TituloServicio"] != DBNull.Value ? row["TituloServicio"].ToString() : string.Empty,
                CategoriaServicio = row["CategoriaServicio"] != DBNull.Value ? row["CategoriaServicio"].ToString() : string.Empty,
                ClienteUsername = DescifrarUsername(row, "ClienteUsername"),
                ArtistaUsername = DescifrarUsername(row, "ArtistaUsername")
            };
        }
    }
}