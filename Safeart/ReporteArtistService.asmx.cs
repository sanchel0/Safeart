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
    [WebService(Namespace = "http://safeart.tp/reportes/", Description = "Datos de reportes para el freelancer")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ReporteArtistService : WebService
    {
        private readonly ReporteBLL _bll = new ReporteBLL();

        // EnableSession: la BLL lee SessionManager.User (usuario y plan)
        [WebMethod(EnableSession = true, Description = "Servicios más pedidos del freelancer logueado (requiere plan Pro o Pro+).")]
        public List<ServicioPedidosBE> ObtenerServiciosMasPedidos()
        {
            ValidarAcceso();

            try
            {
                var datos = _bll.GetServiciosMasPedidos() ?? new List<ServicioPedidosBE>();

                // Ordena de mayor a menor y descarta registros inválidos
                return datos
                    .Where(d => d != null && !string.IsNullOrWhiteSpace(d.Titulo) && d.CantidadPedidos > 0)
                    .OrderByDescending(d => d.CantidadPedidos)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new SoapException("No se pudo obtener el reporte: " + ex.Message,
                                        SoapException.ServerFaultCode, ex);
            }
        }

        [WebMethod(EnableSession = true, Description = "Resumen del reporte: total de pedidos, servicio top y cantidad de servicios.")]
        public ResumenReporteDTO ObtenerResumen()
        {
            var datos = ObtenerServiciosMasPedidos();

            var resumen = new ResumenReporteDTO
            {
                TotalPedidos = datos.Sum(d => d.CantidadPedidos),
                CantidadServicios = datos.Count,
                TieneDatos = datos.Count > 0
            };

            if (resumen.TieneDatos)
            {
                var top = datos.First();
                resumen.ServicioTop = top.Titulo;
                resumen.CantidadServicioTop = top.CantidadPedidos;
                resumen.PorcentajeServicioTop = Math.Round(top.CantidadPedidos * 100.0 / resumen.TotalPedidos, 2);
            }

            return resumen;
        }

        [WebMethod(EnableSession = true, Description = "Detalle con posición y porcentaje de cada servicio sobre el total.")]
        public List<DetalleServicioDTO> ObtenerDetalle()
        {
            var datos = ObtenerServiciosMasPedidos();
            int total = datos.Sum(d => d.CantidadPedidos);

            return datos.Select((d, i) => new DetalleServicioDTO
            {
                Posicion = i + 1,
                Titulo = d.Titulo,
                CantidadPedidos = d.CantidadPedidos,
                Porcentaje = total > 0 ? Math.Round(d.CantidadPedidos * 100.0 / total, 2) : 0
            }).ToList();
        }

        // ----- Validaciones privadas -----
        private void ValidarAcceso()
        {
            if (SessionManager.User == null)
                throw new SoapException("Debe iniciar sesión para acceder al reporte.",
                                        SoapException.ClientFaultCode);

            if (!_bll.PuedeAcceder())
                throw new SoapException("Su plan no incluye el acceso a reportes. Mejore su suscripción.",
                                        SoapException.ClientFaultCode);
        }
    }

    // ----- DTOs (podés moverlos a la capa BE si preferís) -----
    public class ResumenReporteDTO
    {
        public bool TieneDatos { get; set; }
        public int TotalPedidos { get; set; }
        public int CantidadServicios { get; set; }
        public string ServicioTop { get; set; }
        public int CantidadServicioTop { get; set; }
        public double PorcentajeServicioTop { get; set; }
    }

    public class DetalleServicioDTO
    {
        public int Posicion { get; set; }
        public string Titulo { get; set; }
        public int CantidadPedidos { get; set; }
        public double Porcentaje { get; set; }
    }
}