using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Services;
using System.Web.Services.Protocols;

namespace Safeart
{
    [WebService(Namespace = "http://safeart.tp/reportes/", Description = "Datos de ingresos de la plataforma para el administrador")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ReporteAdminService : WebService
    {
        private const int DIAS_PARA_AGRUPAR_POR_MES = 62;
        private const int MAX_DIAS_RANGO = 731; // ~2 años

        private readonly ReporteBLL _reporteBLL = new ReporteBLL();
        private readonly FinanzasBLL _finanzasBLL = new FinanzasBLL();

        // ================== 1) Evolución de comisiones ==================
        [WebMethod(EnableSession = true, Description = "Evolución de las comisiones cobradas en un rango de fechas, más los totales.")]
        public ReporteComisionesBE ObtenerEvolucionComisiones(DateTime desde, DateTime hasta)
        {
            ValidarSesion();
            ValidarRango(desde, hasta);

            try
            {
                return _reporteBLL.GetEvolucionComisiones(desde.Date, FinDeDia(hasta));
            }
            catch (SoapException) { throw; }
            catch (Exception ex)
            {
                throw new SoapException("No se pudo obtener la evolución de comisiones: " + ex.Message,
                                        SoapException.ServerFaultCode, ex);
            }
        }

        // ================== 2) KPIs del período ==================
        [WebMethod(EnableSession = true, Description = "KPIs del período: comisiones, suscripciones, total, fondos en escrow y porcentajes.")]
        public KpiIngresosDTO ObtenerKpisIngresos(DateTime desde, DateTime hasta)
        {
            ValidarSesion();
            ValidarRango(desde, hasta);

            try
            {
                // Siempre todos los tipos: los KPIs no dependen del filtro de la grilla
                var todos = _finanzasBLL.GetIngresosPlataforma(desde.Date, hasta.Date, null).ToList();

                decimal comisiones = todos.Where(x => x.Tipo == TipoIngresoPlataforma.Comision).Sum(x => x.Monto);
                decimal subs = todos.Where(x => x.Tipo == TipoIngresoPlataforma.Suscripcion).Sum(x => x.Monto);
                decimal total = comisiones + subs;

                return new KpiIngresosDTO
                {
                    GananciaComisiones = comisiones,
                    IngresoSuscripciones = subs,
                    TotalIngresos = total,
                    FondosEscrow = _reporteBLL.GetFondosEnEscrow(),   // una sola consulta liviana
                    PorcentajeComisiones = total > 0 ? Math.Round(comisiones * 100m / total, 2) : 0,
                    PorcentajeSuscripciones = total > 0 ? Math.Round(subs * 100m / total, 2) : 0,
                    CantidadMovimientos = todos.Count
                };
            }
            catch (SoapException) { throw; }
            catch (Exception ex)
            {
                throw new SoapException("No se pudieron calcular los KPIs: " + ex.Message,
                                        SoapException.ServerFaultCode, ex);
            }
        }

        // ================== 3) Evolución de ingresos (para el gráfico) ==================
        [WebMethod(EnableSession = true, Description = "Evolución de ingresos agrupada por día o mes, con comisiones y suscripciones por punto.")]
        public EvolucionIngresosDTO ObtenerEvolucionIngresos(DateTime desde, DateTime hasta)
        {
            ValidarSesion();
            ValidarRango(desde, hasta);

            try
            {
                var lista = _finanzasBLL.GetIngresosPlataforma(desde.Date, hasta.Date, null).ToList();

                bool porMes = (hasta.Date - desde.Date).TotalDays > DIAS_PARA_AGRUPAR_POR_MES;
                string formato = porMes ? "MM/yyyy" : "dd/MM";

                var resultado = new EvolucionIngresosDTO
                {
                    Granularidad = porMes ? "Mensual" : "Diaria",
                    Puntos = new List<PuntoIngresosDTO>()
                };

                var grupos = lista
                    .GroupBy(x => ClaveAgrupacion(x.Fecha, porMes))
                    .OrderBy(g => g.Key);

                foreach (var g in grupos)
                {
                    resultado.Puntos.Add(new PuntoIngresosDTO
                    {
                        Etiqueta = g.Key.ToString(formato),
                        Comisiones = g.Where(x => x.Tipo == TipoIngresoPlataforma.Comision).Sum(x => x.Monto),
                        Suscripciones = g.Where(x => x.Tipo == TipoIngresoPlataforma.Suscripcion).Sum(x => x.Monto)
                    });
                }

                return resultado;
            }
            catch (SoapException) { throw; }
            catch (Exception ex)
            {
                throw new SoapException("No se pudo armar la evolución de ingresos: " + ex.Message,
                                        SoapException.ServerFaultCode, ex);
            }
        }

        // ================== Helpers privados ==================
        private static DateTime FinDeDia(DateTime fecha)
        {
            return fecha.Date.AddDays(1).AddSeconds(-1);
        }

        private static DateTime ClaveAgrupacion(DateTime fecha, bool porMes)
        {
            return porMes ? new DateTime(fecha.Year, fecha.Month, 1) : fecha.Date;
        }

        private void ValidarSesion()
        {
            if (SessionManager.User == null)
                throw new SoapException("Debe iniciar sesión para acceder a los reportes de la plataforma.",
                                        SoapException.ClientFaultCode);
        }

        private static void ValidarRango(DateTime desde, DateTime hasta)
        {
            if (desde == default(DateTime) || hasta == default(DateTime))
                throw new SoapException("Rango de fechas inválido.", SoapException.ClientFaultCode);

            if (desde.Date > hasta.Date)
                throw new SoapException("La fecha 'Desde' no puede ser posterior a 'Hasta'.",
                                        SoapException.ClientFaultCode);

            if ((hasta.Date - desde.Date).TotalDays > MAX_DIAS_RANGO)
                throw new SoapException("El rango de fechas no puede superar los 2 años.",
                                        SoapException.ClientFaultCode);
        }
    }

    // ================== DTOs ==================
    public class KpiIngresosDTO
    {
        public decimal GananciaComisiones { get; set; }
        public decimal IngresoSuscripciones { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal FondosEscrow { get; set; }
        public decimal PorcentajeComisiones { get; set; }
        public decimal PorcentajeSuscripciones { get; set; }
        public int CantidadMovimientos { get; set; }
    }

    public class EvolucionIngresosDTO
    {
        public string Granularidad { get; set; }
        public List<PuntoIngresosDTO> Puntos { get; set; }
    }

    public class PuntoIngresosDTO
    {
        public string Etiqueta { get; set; }
        public decimal Comisiones { get; set; }
        public decimal Suscripciones { get; set; }
    }
}