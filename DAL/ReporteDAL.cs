using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ReporteDAL
    {
        public List<ServicioPedidosBE> GetServiciosMasPedidos(int artistaId, int top)
        {
            string query = $@"
            SELECT TOP {top} s.Titulo, COUNT(p.PedidoId) AS Cantidad
            FROM Servicio s
            INNER JOIN Pedido p ON p.ServicioId = s.ServicioId
            WHERE s.ArtistaId = @A
            GROUP BY s.ServicioId, s.Titulo
            ORDER BY Cantidad DESC;";

            var lista = new List<ServicioPedidosBE>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, new SqlParameter[]
            {
            new SqlParameter("@A", SqlDbType.Int) { Value = artistaId }
            }))
            {
                if (r == null) throw new Exception("No se pudo generar el reporte.");

                while (r.Read())
                    lista.Add(new ServicioPedidosBE
                    {
                        Titulo = r["Titulo"].ToString(),
                        CantidadPedidos = Convert.ToInt32(r["Cantidad"])
                    });
            }
            return lista;
        }

        // Comisiones cobradas agrupadas por día (solo filas con Tipo = 'Comision')
        public List<PuntoEvolucionBE> GetComisionesPorDia(DateTime desde, DateTime hasta)
        {
            string query = @"
        SELECT CAST(Fecha AS DATE) AS Dia, SUM(Monto) AS Total
        FROM Transaccion
        WHERE Tipo = 'Comision' AND Fecha BETWEEN @D AND @H
        GROUP BY CAST(Fecha AS DATE)
        ORDER BY Dia;";

            var lista = new List<(DateTime Dia, decimal Total)>();

            using (SqlDataReader r = ConnectionDB.ExecuteReader(query, CommandType.Text, new SqlParameter[]
            {
        new SqlParameter("@D", SqlDbType.DateTime) { Value = desde },
        new SqlParameter("@H", SqlDbType.DateTime) { Value = hasta }
            }))
            {
                if (r == null) throw new Exception("No se pudo generar el reporte de comisiones.");
                while (r.Read())
                    lista.Add((Convert.ToDateTime(r["Dia"]), Convert.ToDecimal(r["Total"])));
            }

            // Se devuelve con la fecha en Etiqueta (yyyy-MM-dd); la BLL la agrupa por día/mes
            return lista.Select(x => new PuntoEvolucionBE { Etiqueta = x.Dia.ToString("yyyy-MM-dd"), Monto = x.Total }).ToList();
        }

        // Total movido en el período: lo liberado a artistas + la comisión cobrada
        public decimal GetTotalTransaccionado(DateTime desde, DateTime hasta)
        {
            return Escalar(@"SELECT ISNULL(SUM(Monto), 0) FROM Transaccion
                     WHERE Tipo IN ('Liberacion', 'Comision') AND Fecha BETWEEN @D AND @H;",
                new SqlParameter("@D", SqlDbType.DateTime) { Value = desde },
                new SqlParameter("@H", SqlDbType.DateTime) { Value = hasta });
        }

        // Fondos retenidos hoy en toda la plataforma (aún no liquidados)
        public decimal GetFondosEnEscrow()
        {
            return Escalar("SELECT ISNULL(SUM(MontoRetenido), 0) FROM Escrow WHERE FechaLiquidacion IS NULL;");
        }

        private decimal Escalar(string query, params SqlParameter[] ps)
        {
            object r = ConnectionDB.ExecuteScalar(query, CommandType.Text, ps);
            if (r == null || r == DBNull.Value) throw new Exception("Error al consultar los datos del reporte.");
            return Convert.ToDecimal(r);
        }
    }
}
