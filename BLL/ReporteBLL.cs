using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ReporteBLL
    {
        private ReporteDAL dal = new ReporteDAL();

        public bool PuedeAcceder()
        {
            //return SuscripcionBLL.PlanTieneReportes(new SuscripcionBLL().GetPlanActualId());
            return new SuscripcionBLL().GetReglasActuales().TieneReportes;
        }

        public decimal GetFondosEnEscrow()
        {
            return dal.GetFondosEnEscrow();
        }

        public List<ServicioPedidosBE> GetServiciosMasPedidos()
        {
            if (!PuedeAcceder())
                throw new Exception("Su plan no incluye el acceso a reportes. Mejore su suscripción.");

            return dal.GetServiciosMasPedidos(SessionManager.User.ID, 10);
        }

        public ReporteComisionesBE GetEvolucionComisiones(DateTime desde, DateTime hasta)
        {

            if (desde > hasta)
                throw new Exception("La fecha 'Desde' no puede ser posterior a 'Hasta'.");

            var filas = dal.GetComisionesPorDia(desde, hasta)
                           .Select(f => new { Fecha = DateTime.ParseExact(f.Etiqueta, "yyyy-MM-dd", null), f.Monto })
                           .ToList();

            bool porMes = (hasta.Date - desde.Date).TotalDays > 62;   // rangos largos: se agrupa por mes

            var r = new ReporteComisionesBE { Granularidad = porMes ? "Mensual" : "Diaria" };

            if (!porMes)
            {
                for (DateTime d = desde.Date; d <= hasta.Date; d = d.AddDays(1))
                    r.Puntos.Add(new PuntoEvolucionBE
                    {
                        Etiqueta = d.ToString("dd/MM"),
                        Monto = filas.Where(f => f.Fecha.Date == d).Sum(f => f.Monto)
                    });
            }
            else
            {
                for (DateTime m = new DateTime(desde.Year, desde.Month, 1); m <= hasta; m = m.AddMonths(1))
                    r.Puntos.Add(new PuntoEvolucionBE
                    {
                        Etiqueta = m.ToString("MM/yyyy"),
                        Monto = filas.Where(f => f.Fecha.Year == m.Year && f.Fecha.Month == m.Month).Sum(f => f.Monto)
                    });
            }

            r.TotalComisiones = filas.Sum(f => f.Monto);
            r.TotalTransaccionado = dal.GetTotalTransaccionado(desde, hasta);
            r.FondosEscrow = dal.GetFondosEnEscrow();
            return r;
        }
    }
}
