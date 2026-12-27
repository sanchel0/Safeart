using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.DataVisualization.Charting;

namespace Safeart
{
    public partial class Reportes : BasePage
    {
        protected override Patente? PatenteRequerida => Patente.PagarPlan;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!new ReporteBLL().PuedeAcceder())
                {
                    Response.Redirect("Suscripcion.aspx", false);
                    return;
                }

                if (!IsPostBack)
                {
                    CargarReporte();
                }

                chartServicios.ChartAreas["Main"].AxisY.Title = Traducir("Cantidad de pedidos");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void CargarReporte()
        {
            lblError.Visible = false;
            lblInfo.Visible = false;
            lblSubtitulo.Text = Traducir("Tus servicios más pedidos. Te ayuda a ver qué demanda tu trabajo.");

            var servicio = new ReporteArtistService();
            ResumenReporteDTO resumen = servicio.ObtenerResumen();
            List<DetalleServicioDTO> detalle = servicio.ObtenerDetalle();

            var serie = chartServicios.Series["Pedidos"];
            serie.Points.Clear();

            foreach (var d in detalle)
            {
                serie.Points.AddXY(d.Titulo, d.CantidadPedidos);
            }

            chartServicios.ChartAreas["Main"].AxisY.Title = Traducir("Cantidad de pedidos");

            if (!resumen.TieneDatos)
            {
                lblInfo.Text = Traducir("Todavía no recibiste pedidos para mostrar en el reporte.");
                lblInfo.Visible = true;
                pnlResumen.Visible = false;
                pnlGrafico.Visible = false;
                pnlTabla.Visible = false;
                btnDescargar.Enabled = false;
                return;
            }

            litKpiTotalTitulo.Text = Traducir("Total de pedidos");
            litKpiTopTitulo.Text = Traducir("Servicio más pedido");
            litKpiServiciosTitulo.Text = Traducir("Servicios con pedidos");

            lblTotalPedidos.Text = resumen.TotalPedidos.ToString("N0");
            lblServicioTop.Text = string.Format("{0}", Server.HtmlEncode(resumen.ServicioTop));
            lblCantidadServicios.Text = resumen.CantidadServicios.ToString("N0");

            gvDetalle.Columns[1].HeaderText = Traducir("Servicio");
            gvDetalle.Columns[2].HeaderText = Traducir("Pedidos");
            gvDetalle.Columns[3].HeaderText = Traducir("% del total");

            gvDetalle.DataSource = detalle;
            gvDetalle.DataBind();

            pnlResumen.Visible = true;
            pnlGrafico.Visible = true;
            pnlTabla.Visible = true;
            btnDescargar.Enabled = true;
        }

        protected void btnDescargar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarReporte();
                using (var ms = new MemoryStream())
                {
                    chartServicios.SaveImage(ms, ChartImageFormat.Png);
                    byte[] bytes = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "image/png";
                    Response.AddHeader("Content-Disposition", "attachment; filename=reporte_servicios.png");
                    Response.AddHeader("Content-Length", bytes.Length.ToString());
                    Response.BinaryWrite(bytes);
                    Response.Flush();
                    Response.SuppressContent = true;
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MisFinanzas.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }
    }
}