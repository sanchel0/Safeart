using BE;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DAL
{
    public class IntercambioDAL
    {
        public int Insert(IntercambioBE i, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO IntercambioArchivo (PedidoId, UsuarioId, Etapa, Tipo, Comentario, Fecha, DVH)
                VALUES (@PedidoId, @UsuarioId, @Etapa, @Tipo, @Comentario, @Fecha, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@PedidoId", SqlDbType.Int) { Value = i.PedidoId },
                new SqlParameter("@UsuarioId", SqlDbType.Int) { Value = i.UsuarioId },
                new SqlParameter("@Etapa", SqlDbType.VarChar, 30) { Value = i.Etapa },
                new SqlParameter("@Tipo", SqlDbType.VarChar, 30) { Value = i.Tipo },
                new SqlParameter("@Comentario", SqlDbType.NVarChar, 1000) { Value = (object)i.Comentario ?? DBNull.Value },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = i.Fecha },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = i.DVH ?? string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        public int InsertArchivo(ArchivoBE a, TransaccionDB tx)
        {
            string query = @"
                INSERT INTO Archivo (IntercambioArchivoId, NombreArchivo, UrlArchivo, TipoArchivo, FechaCarga, DVH)
                VALUES (@IntercambioId, @Nombre, @Url, @Tipo, @Fecha, @DVH);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ps =
            {
                new SqlParameter("@IntercambioId", SqlDbType.Int) { Value = a.IntercambioArchivoId },
                new SqlParameter("@Nombre", SqlDbType.NVarChar, 150) { Value = a.NombreArchivo },
                new SqlParameter("@Url", SqlDbType.VarChar, 500) { Value = a.UrlArchivo },
                new SqlParameter("@Tipo", SqlDbType.VarChar, 50) { Value = a.TipoArchivo },
                new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = DateTime.Now },
                new SqlParameter("@DVH", SqlDbType.Char, 64) { Value = a.DVH ?? string.Empty }
            };

            return Convert.ToInt32(tx.ExecuteScalar(query, ps));
        }

        // Cantidad de revisiones pedidas por el cliente en una etapa (ERR024)
        public int ContarRevisiones(int pPedidoId, string pEtapa, string pTipo)
        {
            string query = "SELECT COUNT(*) FROM IntercambioArchivo WHERE PedidoId = @P AND Etapa = @E AND Tipo = @T;";

            SqlParameter[] ps =
            {
                new SqlParameter("@P", SqlDbType.Int) { Value = pPedidoId },
                new SqlParameter("@E", SqlDbType.VarChar, 30) { Value = pEtapa },
                new SqlParameter("@T", SqlDbType.VarChar, 30) { Value = pTipo }
            };

            object r = ConnectionDB.ExecuteScalar(query, CommandType.Text, ps);
            if (r == null || r == DBNull.Value)
                throw new Exception("No se pudo ejecutar la consulta.");

            return Convert.ToInt32(r);
        }

        private static string DescifrarTexto(object valor)
        {
            if (valor == null || valor == DBNull.Value) return string.Empty;
            string texto = valor.ToString();
            return string.IsNullOrWhiteSpace(texto) ? string.Empty : CryptoManager.Decrypt(texto);
        }

        // Historial completo, en orden cronológico, con sus archivos
        public List<IntercambioBE> GetByPedido(int pPedidoId)
        {
            string query = @"
                SELECT i.IntercambioArchivoId, i.PedidoId, i.UsuarioId, i.Etapa, i.Tipo, i.Comentario, i.Fecha, i.DVH,
                       u.Username AS AutorUsername
                FROM IntercambioArchivo i
                INNER JOIN Usuario u ON u.UsuarioId = i.UsuarioId
                WHERE i.PedidoId = @P
                ORDER BY i.Fecha, i.IntercambioArchivoId;";

            var lista = new List<IntercambioBE>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@P", SqlDbType.Int) { Value = pPedidoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");

                while (r.Read())
                {
                    lista.Add(new IntercambioBE
                    {
                        IntercambioArchivoId = Convert.ToInt32(r["IntercambioArchivoId"]),
                        PedidoId = Convert.ToInt32(r["PedidoId"]),
                        UsuarioId = Convert.ToInt32(r["UsuarioId"]),
                        Etapa = r["Etapa"].ToString(),
                        Tipo = r["Tipo"].ToString(),
                        Comentario = r["Comentario"] != DBNull.Value ? r["Comentario"].ToString() : null,
                        Fecha = Convert.ToDateTime(r["Fecha"]),
                        DVH = r["DVH"].ToString(),
                        AutorUsername = DescifrarTexto(r["AutorUsername"])
                    });
                }
            }

            if (lista.Count == 0) return lista;

            string queryArchivos = @"
                SELECT a.ArchivoId, a.IntercambioArchivoId, a.NombreArchivo, a.UrlArchivo, a.TipoArchivo, a.FechaCarga, a.DVH
                FROM Archivo a
                INNER JOIN IntercambioArchivo i ON i.IntercambioArchivoId = a.IntercambioArchivoId
                WHERE i.PedidoId = @P
                ORDER BY a.ArchivoId;";

            var porId = lista.ToDictionary(x => x.IntercambioArchivoId);

            using (SqlDataReader r = ConnectionDB.ExecuteReader(queryArchivos, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@P", SqlDbType.Int) { Value = pPedidoId } }))
            {
                if (r == null) throw new Exception("No se pudo ejecutar la consulta.");

                while (r.Read())
                {
                    int intercambioId = Convert.ToInt32(r["IntercambioArchivoId"]);
                    porId[intercambioId].Archivos.Add(new ArchivoBE
                    {
                        ArchivoId = Convert.ToInt32(r["ArchivoId"]),
                        IntercambioArchivoId = intercambioId,
                        NombreArchivo = r["NombreArchivo"].ToString(),
                        UrlArchivo = r["UrlArchivo"].ToString(),
                        TipoArchivo = r["TipoArchivo"].ToString(),
                        FechaCarga = Convert.ToDateTime(r["FechaCarga"]),
                        DVH = r["DVH"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}