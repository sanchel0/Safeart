using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class GestionFinanciera : BasePage
    {
        protected override Patente? PatenteRequerida => Patente.GestionFinanciera;

        private ComisionBLL comisionBLL = new ComisionBLL();
        private FinanzasBLL finanzasBLL = new FinanzasBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            ConfigurarXml();
            TraducirGrilla();
            TraducirControles();
            if (IsPostBack) return;

            var hoy = DateTime.Today;
            var primerDiaMes = new DateTime(hoy.Year, hoy.Month, 1);

            txtFechaDesde.Text = primerDiaMes.ToString("yyyy-MM-dd");
            txtFechaHasta.Text = hoy.ToString("yyyy-MM-dd");

            CargarDatosGlobales();
            CalcularMetricas();
            CargarIngresos();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CalcularMetricas();
            gvIngresos.PageIndex = 0;
            CargarIngresos();
        }

        private static DateTime? Fecha(string texto)
        {
            DateTime f;
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out f) ? f : (DateTime?)null;
        }

        private void TraducirControles()
        {
            // DropDownList de tipo de ingreso (manteniendo Values)
            if (ddlTipoIngreso.Items.Count >= 3)
            {
                ddlTipoIngreso.Items[0].Text = Traducir("Todos");
                ddlTipoIngreso.Items[1].Text = Traducir("Pagos de suscripción");
                ddlTipoIngreso.Items[2].Text = Traducir("Comisiones sobre transacciones");
            }

            // Grilla gvIngresos
            gvIngresos.EmptyDataText = Traducir("No hay ingresos en el período seleccionado.");
            if (gvIngresos.Columns.Count >= 5)
            {
                gvIngresos.Columns[0].HeaderText = Traducir("Fecha");
                gvIngresos.Columns[1].HeaderText = Traducir("Tipo");
                gvIngresos.Columns[2].HeaderText = Traducir("Detalle");
                gvIngresos.Columns[3].HeaderText = Traducir("Artista");
                gvIngresos.Columns[4].HeaderText = Traducir("Monto");
            }

            // Gráfico chartEvolucion
            chartEvolucion.Series["Comisiones"].LegendText = Traducir("Comisiones");
            chartEvolucion.Series["Suscripciones"].LegendText = Traducir("Suscripciones");

            // Exportador XML
            xmlIngresos.Traductor = Traducir;
        }

        private void ConfigurarXml()
        {
            xmlIngresos.Texto = Traducir("Exportar XML");
            xmlIngresos.Raiz = Traducir("IngresosPlataforma");
            xmlIngresos.Elemento = Traducir("Ingreso");
            xmlIngresos.NombreArchivo = "ingresos_plataforma";

            xmlIngresos.Filtros = new Dictionary<string, string>
    {
        { Traducir("Desde"), txtFechaDesde.Text },
        { Traducir("Hasta"), txtFechaHasta.Text },
        { Traducir("Tipo"), string.IsNullOrEmpty(ddlTipoIngreso.SelectedValue)
                            ? Traducir("Todos")
                            : TextoTipo(ddlTipoIngreso.SelectedValue) }
    };

            xmlIngresos.ProveedorDatos = () => finanzasBLL.GetIngresosPlataforma(
                Fecha(txtFechaDesde.Text), Fecha(txtFechaHasta.Text), ddlTipoIngreso.SelectedValue);

            // Traduce los nombres de las etiquetas (Fecha, Tipo, Detalle, Usuario, PedidoId, Monto, generado, cantidad, Filtros)
            xmlIngresos.Traductor = Traducir;

            // Traduce los valores
            xmlIngresos.TraductorValor = TraducirValorXml;
        }

        // Traduce los VALORES de cada propiedad exportada al XML
        private string TraducirValorXml(string propiedad, string valor)
        {
            switch (propiedad)
            {
                case "Tipo":
                    return TextoTipo(valor);   // Suscripcion / Comision -> texto traducido
                case "Detalle":
                    return Traducir(valor);    // nombre del plan (ej: "Plan Pro") o título del servicio
                default:
                    return valor;
            }
        }

        private void CargarIngresos()
        {
            try
            {
                var lista = finanzasBLL.GetIngresosPlataforma(Fecha(txtFechaDesde.Text), Fecha(txtFechaHasta.Text), ddlTipoIngreso.SelectedValue);
                litTotalIngresos.Text = "$" + lista.Sum(x => x.Monto).ToString("N2", new CultureInfo("es-AR"));
                gvIngresos.DataSource = lista;
                gvIngresos.DataBind();
            }
            catch (Exception ex) { MostrarError(TraducirError(ex.Message)); }
        }

        protected void gvIngresos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvIngresos.PageIndex = e.NewPageIndex;
            CargarIngresos();
        }

        protected string TextoTipo(object tipo)
        {
            return Traducir((string)tipo == TipoIngresoPlataforma.Suscripcion
                ? "Pago de suscripción"
                : "Comisión sobre transacción");
        }

        private void CargarDatosGlobales()
        {
            /*OcultarMensajes();
            try
            {
                ComisionBE comisionActiva = comisionBLL.GetComisionActiva();

                litComisionActual.Text = comisionActiva != null
                    ? comisionActiva.Porcentaje.ToString("N2", CultureInfo.InvariantCulture)
                    : "0.00 (Sin configurar)";
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }*/
        }

        protected void btnActualizarComision_Click(object sender, EventArgs e)
        {
            /*OcultarMensajes();
            try
            {
                if (!decimal.TryParse(txtNuevoPorcentaje.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal nuevoPorcentaje))
                    throw new Exception("Porcentaje inválido. Ingrese un valor numérico.");

                comisionBLL.ActualizarComision(nuevoPorcentaje);

                txtNuevoPorcentaje.Text = string.Empty;
                CargarDatosGlobales();
                MostrarExito("Comisión global actualizada exitosamente.");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }*/
        }


        // Llama al ASMX, arma el gráfico con lo que devuelve y devuelve los totales
        private ReporteComisionesBE ObtenerReporte()
        {
            if (!DateTime.TryParse(txtFechaDesde.Text, out DateTime desde) ||
                !DateTime.TryParse(txtFechaHasta.Text, out DateTime hasta))
                throw new Exception("Rango de fechas inválido.");

            if (desde > hasta)
                throw new Exception("La fecha 'Desde' no puede ser posterior a 'Hasta'.");

            hasta = hasta.AddDays(1).AddSeconds(-1); // incluir todo el día final

            var reporte = new ReporteAdminService().ObtenerEvolucionComisiones(desde, hasta);

            /*var serie = chartEvolucion.Series["Comisiones"];
            serie.Points.Clear();
            foreach (var p in reporte.Puntos)
                serie.Points.AddXY(p.Etiqueta, p.Monto);

            chartEvolucion.Titles.Clear();
            chartEvolucion.Titles.Add($"Evolución de comisiones ({reporte.Granularidad.ToLower()})");*/

            ArmarGrafico(Fecha(txtFechaDesde.Text).Value, Fecha(txtFechaHasta.Text).Value);

            return reporte;
        }

        // Agrupa por día (o por mes si el rango supera ~2 meses). Una serie por tipo de ingreso.
        private void ArmarGrafico(DateTime desde, DateTime hasta)
        {
            var evo = new ReporteAdminService().ObtenerEvolucionIngresos(desde, hasta);

            var serieCom = chartEvolucion.Series["Comisiones"];
            var serieSub = chartEvolucion.Series["Suscripciones"];
            serieCom.LegendText = Traducir("Comisiones");
            serieSub.LegendText = Traducir("Suscripciones");
            serieCom.Points.Clear();
            serieSub.Points.Clear();

            foreach (var p in evo.Puntos)
            {
                serieCom.Points.AddXY(p.Etiqueta, p.Comisiones);
                serieSub.Points.AddXY(p.Etiqueta, p.Suscripciones);
            }

            chartEvolucion.Titles.Clear();
            chartEvolucion.Titles.Add(Traducir(evo.Granularidad == "Mensual"
                ? "Evolución de ingresos (mensual)"
                : "Evolución de ingresos (diaria)"));
        }

        private void TraducirGrilla()
        {
            foreach (DataControlField col in gvIngresos.Columns)
                col.HeaderText = Traducir(col.HeaderText);
        }

        private void CalcularMetricas()
        {
            OcultarMensajes();
            try
            {
                DateTime desde, hasta;
                ObtenerRango(out desde, out hasta);

                var kpis = new ReporteAdminService().ObtenerKpisIngresos(desde, hasta);
                ArmarGrafico(desde, hasta);

                var ar = new CultureInfo("es-AR");
                litGananciaComisiones.Text = "$" + kpis.GananciaComisiones.ToString("N2", ar);
                litIngresoSubs.Text = "$" + kpis.IngresoSuscripciones.ToString("N2", ar);
                litTotalIngresosKpi.Text = "$" + kpis.TotalIngresos.ToString("N2", ar);
                litFondosEscrow.Text = "$" + kpis.FondosEscrow.ToString("N2", ar);

                MostrarExito(Traducir("Métricas calculadas correctamente para el período seleccionado."));
            }
            catch (Exception ex) { MostrarError(TraducirError(ex.Message)); }
        }

        // Descarga el gráfico como PNG (el ASMX solo da los datos; esto lo hace el aspx)
        protected void btnExportar_Click(object sender, EventArgs e)
        {
            OcultarMensajes();
            try
            {
                DateTime desde, hasta;
                ObtenerRango(out desde, out hasta);
                ArmarGrafico(desde, hasta);

                using (var ms = new MemoryStream())
                {
                    chartEvolucion.SaveImage(ms, ChartImageFormat.Png);
                    Response.Clear();
                    Response.ContentType = "image/png";
                    Response.AddHeader("Content-Disposition", "attachment; filename=evolucion_ingresos.png");
                    Response.BinaryWrite(ms.ToArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        private void ObtenerRango(out DateTime desde, out DateTime hasta)
        {
            var d = Fecha(txtFechaDesde.Text);
            var h = Fecha(txtFechaHasta.Text);
            if (d == null || h == null)
                throw new Exception("Rango de fechas inválido.");
            desde = d.Value;
            hasta = h.Value;
        }

        protected void btnIrAPlanes_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoPlanes.aspx", false);
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Index.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            OcultarMensajes();
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            OcultarMensajes();
            lblExito.Text = Server.HtmlEncode(mensaje);
            lblExito.Visible = true;
        }

        private void OcultarMensajes()
        {
            lblError.Visible = false;
            lblExito.Visible = false;
        }
    }
}