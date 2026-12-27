using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class MisFinanzas : BasePage
    {
        private FinanzasBLL finanzasBLL = new FinanzasBLL();
        private SuscripcionBLL suscripcionBLL = new SuscripcionBLL();
        private PlanSuscripcionBLL planBLL = new PlanSuscripcionBLL();
        private ResumenSuscripcion _resumen;

        // Asignarla a los roles Cliente y Artista
        protected override Patente? PatenteRequerida => Patente.MisFinanzas;

        private bool ModalAbierto
        {
            get { return (bool?)ViewState["Modal"] ?? false; }
            set { ViewState["Modal"] = value; }
        }

        private string TabActual
        {
            get { return (string)ViewState["Tab"] ?? "ingresos"; }
            set { ViewState["Tab"] = value; }
        }

        private SuscripcionBE _vigente;
        private Dictionary<int, string> _estados;

        protected bool TieneVigente { get { return _vigente != null; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool artista = FinanzasBLL.EsArtista();
            bool cliente = FinanzasBLL.EsCliente();

            pnlCliente.Visible = cliente;
            pnlArtista.Visible = artista;

            if (!artista && !cliente)
            {
                MostrarError("Este módulo es solo para clientes y artistas.");
                return;
            }
            ConfigurarXml();
            TraducirGrillas();
            btnReportesArtista.Enabled = PuedeVerReportes;

            if (PuedeVerReportes)
            {
                btnReportesArtista.ToolTip = Traducir("Acceder a los reportes de rendimiento");
            }
            else
            {
                btnReportesArtista.Style["opacity"] = "0.6";
                btnReportesArtista.Style["cursor"] = "not-allowed";
                btnReportesArtista.ToolTip = Traducir("Debe mejorar su suscripción para acceder a los reportes.");
            }
            try
            {
                // Los planes se vuelven a enlazar en cada request para que los botones del modal respondan
                if (artista)
                {
                    _resumen = suscripcionBLL.GetResumen();
                    rptPlanes.DataSource = planBLL.GetActivos();
                    _vigente = suscripcionBLL.GetVigente();
                    rptPlanes.DataBind();
                    pnlModal.Visible = ModalAbierto;
                }
            }
            catch (Exception)
            {
                MostrarError("Se produjo un error al consultar la suscripción.");
                return;
            }

            if (IsPostBack) return;

            RestaurarFechas();

            if (Session["MsgExito"] != null)
            {
                lblExito.Text = Server.HtmlEncode(Session["MsgExito"].ToString());
                lblExito.Visible = true;
                Session.Remove("MsgExito");
            }

            if (cliente) { CargarCustodia(); CargarCliente(); }
            if (artista) { CargarResumen(); AplicarTab(); CargarIngresos(); CargarSubs(); }
            
        }

        // ===================== Utilidades =====================
        // Se configura en cada request: el clic del botón se procesa después de Page_Load.
        // Los proveedores traen TODO el rango filtrado (no solo la página del grid).
        private void ConfigurarXml()
        {
            // ---- Cliente ----
            xmlCli.Raiz = Traducir("MovimientosCliente");
            xmlCli.Elemento = Traducir("Movimiento");
            xmlCli.NombreArchivo = "movimientos_cliente";
            xmlCli.Filtros = new Dictionary<string, string> {
        { Traducir("Desde"), txtDesdeCli.Text },
        { Traducir("Hasta"), txtHastaCli.Text }
    };
            xmlCli.Traductor = Traducir;
            xmlCli.TraductorValor = TraducirValorXml;
            xmlCli.ProveedorDatos = () => finanzasBLL.GetMovimientosCliente(Fecha(txtDesdeCli.Text), Fecha(txtHastaCli.Text));

            // ---- Ingresos artista ----
            xmlIng.Raiz = Traducir("IngresosArtista");
            xmlIng.Elemento = Traducir("Ingreso");
            xmlIng.NombreArchivo = "ingresos_artista";
            xmlIng.Filtros = new Dictionary<string, string> {
        { Traducir("Desde"), txtDesdeIng.Text },
        { Traducir("Hasta"), txtHastaIng.Text }
    };
            xmlIng.Traductor = Traducir;
            xmlIng.TraductorValor = TraducirValorXml;
            xmlIng.ProveedorDatos = () => finanzasBLL.GetIngresosArtista(Fecha(txtDesdeIng.Text), Fecha(txtHastaIng.Text));

            // ---- Pagos de suscripción ----
            xmlSub.Raiz = Traducir("PagosSuscripcion");
            xmlSub.Elemento = Traducir("Pago");
            xmlSub.NombreArchivo = "pagos_suscripcion";
            xmlSub.Filtros = new Dictionary<string, string> {
        { Traducir("Desde"), txtDesdeSub.Text },
        { Traducir("Hasta"), txtHastaSub.Text }
    };
            xmlSub.Traductor = Traducir;
            xmlSub.TraductorValor = TraducirValorXml;
            //xmlSub.ProveedorDatos = () => finanzasBLL.GetPagosSuscripcion(Fecha(txtDesdeSub.Text), Fecha(txtHastaSub.Text));
            xmlSub.ProveedorDatos = () => MovimientosSub();
        }

        // Versión en texto plano (sin HTML) para el XML
        private string MedioTexto(string m)
        {
            if (string.IsNullOrEmpty(m)) return "";
            string t = Traducir(m);
            if (t != m) return t;
            if (m == "TarjetaCredito") return Traducir("Tarjeta de crédito");
            if (m == "TarjetaDebito") return Traducir("Tarjeta de débito");
            return m;
        }

        // Traduce los VALORES de cada propiedad exportada al XML
        private string TraducirValorXml(string propiedad, string valor)
        {
            switch (propiedad)
            {
                case "MedioPago":
                    return MedioTexto(valor);
                case "Tipo":
                case "TipoTexto":
                case "Concepto":
                    return Traducir(valor);
                default:
                    return valor;
            }
        }

        private void TraducirGrillas()
        {
            // gvCliente
            gvCliente.Columns[0].HeaderText = Traducir("Fecha");
            gvCliente.Columns[1].HeaderText = Traducir("Pedido Nº");
            gvCliente.Columns[2].HeaderText = Traducir("Servicio");
            gvCliente.Columns[3].HeaderText = Traducir("Movimiento");
            gvCliente.Columns[4].HeaderText = Traducir("Medio de pago");
            gvCliente.Columns[5].HeaderText = Traducir("Monto");
            gvCliente.Columns[6].HeaderText = Traducir("Comprobante");

            // gvIngresos
            gvIngresos.Columns[0].HeaderText = Traducir("Fecha");
            gvIngresos.Columns[1].HeaderText = Traducir("Pedido Nº");
            gvIngresos.Columns[2].HeaderText = Traducir("Servicio");
            gvIngresos.Columns[3].HeaderText = Traducir("Monto total");
            gvIngresos.Columns[4].HeaderText = Traducir("Comisión descontada");
            gvIngresos.Columns[5].HeaderText = Traducir("Neto liberado");
            gvIngresos.Columns[6].HeaderText = Traducir("Comprobante");

            // gvSubs
            gvSubs.Columns[0].HeaderText = Traducir("Fecha de pago");
            gvSubs.Columns[1].HeaderText = Traducir("Plan");
            gvSubs.Columns[2].HeaderText = Traducir("Vigencia");
            gvSubs.Columns[3].HeaderText = Traducir("Estado");
            gvSubs.Columns[4].HeaderText = Traducir("Medio de pago");
            gvSubs.Columns[5].HeaderText = Traducir("Monto");
            gvSubs.Columns[6].HeaderText = Traducir("Comprobante");
        }

        private void RestaurarFechas()
        {
            string desde = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
            string hasta = DateTime.Today.ToString("yyyy-MM-dd");
            txtDesdeCli.Text = txtDesdeIng.Text = txtDesdeSub.Text = desde;
            txtHastaCli.Text = txtHastaIng.Text = txtHastaSub.Text = hasta;
        }

        private static DateTime? Fecha(string texto)
        {
            DateTime f;
            return DateTime.TryParseExact((texto ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out f) ? f : (DateTime?)null;
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            //lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        // ===================== Cliente =====================

        private void CargarCustodia()
        {
            try { litCustodia.Text = finanzasBLL.GetFondosEnCustodia().ToString("C2"); }
            catch (Exception) { MostrarError("Se produjo un error al consultar los fondos en custodia."); }
        }

        private void CargarCliente()
        {
            try
            {
                gvCliente.DataSource = finanzasBLL.GetMovimientosCliente(Fecha(txtDesdeCli.Text), Fecha(txtHastaCli.Text));
                gvCliente.DataBind();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        protected void btnFiltrarCli_Click(object sender, EventArgs e) { gvCliente.PageIndex = 0; CargarCliente(); }

        protected void btnLimpiarCli_Click(object sender, EventArgs e)
        {
            RestaurarFechas();
            gvCliente.PageIndex = 0;
            CargarCliente();
        }

        protected void gvCliente_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCliente.PageIndex = e.NewPageIndex;
            CargarCliente();
        }

        // ===================== Artista: suscripción y planes =====================

        private void CargarResumen()
        {
            if (_resumen != null && _resumen.Vigente)
            {
                litPlan.Text = Server.HtmlEncode(_resumen.NombrePlan ?? "—");
                litVence.Text = _resumen.Vence.Value.ToString("dd/MM/yyyy");
                litDias.Text = _resumen.DiasRestantes.ToString();
            }
            else
            {
                litPlan.Text = Traducir("Sin suscripción vigente");
                litVence.Text = "—";
                litDias.Text = "0";
            }
            btnCancelarSub.Visible = _vigente != null && _vigente.Estado == EstadoSuscripcion.Activa;
            if (_vigente != null && _vigente.Estado == EstadoSuscripcion.Baja)
            {
                lblBaja.Text = Traducir("Baja registrada. Tu plan sigue activo hasta el vencimiento.");
                lblBaja.Visible = true;
            }
        }

        protected void btnCancelarSub_Click(object sender, EventArgs e)
        {
            if (_vigente == null || _vigente.Estado != EstadoSuscripcion.Activa) return;

            bool arrepentimiento = SuscripcionBLL.PuedeArrepentirse(_vigente);
            ViewState["CancelarId"] = _vigente.SuscripcionId;
            ViewState["Arrepentimiento"] = arrepentimiento;

            string plan = Traducir(_vigente.NombrePlan);
            string texto = arrepentimiento
                ? string.Format(Traducir("¿Confirmás que querés cancelar tu plan {0} con reembolso? Se cortará el acceso ahora, volverás al plan Basic y se te reintegrarán {1}."),
                    plan, FacturaBLL.CalcularCobro(_vigente.PrecioContratado).Total.ToString("C2"))
                : string.Format(Traducir("¿Confirmás que deseás dar de baja tu plan {0}? Vas a conservar los beneficios hasta el {1} y después volverás al plan Basic."),
                    plan, _vigente.FechaVencimiento.ToString("dd/MM/yyyy"));

            litCancelar.Text = Server.HtmlEncode(texto);
            btnConfirmarCancelar.Text = Traducir(arrepentimiento ? "Confirmar baja" : "Confirmar baja");
            pnlCancelar.Visible = true;
        }

        protected void btnVolverCancelar_Click(object sender, EventArgs e)
        {
            pnlCancelar.Visible = false;
        }

        protected void btnConfirmarCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                bool arrepentimiento = (bool)ViewState["Arrepentimiento"];
                //suscripcionBLL.Cancelar((int)ViewState["CancelarId"], arrepentimiento);
                int id = (int)ViewState["CancelarId"];
                if (arrepentimiento)
                {
                    decimal monto = suscripcionBLL.GetMontoReembolso(id);
                    var resp = new PasarelaService().ProcesarPayout(monto);   // simulado
                    if (resp.Estado != "Transferido")
                        throw new Exception("La pasarela rechazó el reembolso.");
                }
                suscripcionBLL.Cancelar(id, arrepentimiento);
                Session["MsgExito"] = Traducir(arrepentimiento
                    ? "Baja registrado. Volviste al plan Basic."
                    : "Baja registrada.");
                Response.Redirect("MisFinanzas.aspx", false);
            }
            catch (Exception ex)
            {
                pnlCancelar.Visible = false;
                MostrarError(ex.Message);
            }
        }

        private List<MovimientoFinancieroBE> MovimientosSub()
        {
            DateTime? desde = Fecha(txtDesdeSub.Text), hasta = Fecha(txtHastaSub.Text);
            return finanzasBLL.GetPagosSuscripcion(desde, hasta)
                .Concat(suscripcionBLL.GetReembolsos(desde, hasta))
                .OrderByDescending(m => m.Fecha)
                .ToList();
        }

        protected void btnPlanes_Click(object sender, EventArgs e)
        {
            ModalAbierto = true;
            pnlModal.Visible = true;
        }

        protected void btnCerrarModal_Click(object sender, EventArgs e)
        {
            ModalAbierto = false;
            pnlModal.Visible = false;
        }

        /*protected void rptPlanes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Elegir")
            {
                ModalAbierto = false;
                Response.Redirect("PagarSuscripcion.aspx?planId=" + e.CommandArgument, true);
            }
        }*/

        protected bool EsActual(object planId)
        {
            return _resumen != null && _resumen.Vigente && _resumen.PlanSuscripcionId.HasValue
                   && _resumen.PlanSuscripcionId.Value == Convert.ToInt32(planId);
        }

        // Cada línea de la descripción es un beneficio
        protected string Beneficios(object descripcion)
        {
            string d = descripcion as string;
            if (string.IsNullOrWhiteSpace(d)) return "<li>" + Traducir("Sin descripción") + "</li>";

            return string.Join("", d.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(l => "<li>" + Server.HtmlEncode(l.Trim()) + "</li>"));
        }

        // ===================== Artista: pestañas =====================

        private void AplicarTab()
        {
            bool ingresos = TabActual == "ingresos";
            pnlIngresos.Visible = ingresos;
            pnlSubs.Visible = !ingresos;
            btnTabIngresos.CssClass = ingresos ? "sa-btn-primary" : "sa-btn-secondary";
            btnTabSubs.CssClass = ingresos ? "sa-btn-secondary" : "sa-btn-primary";
        }

        protected void btnTabIngresos_Click(object sender, EventArgs e) { TabActual = "ingresos"; AplicarTab(); CargarIngresos(); }
        protected void btnTabSubs_Click(object sender, EventArgs e) { TabActual = "subs"; AplicarTab(); CargarSubs(); }

        // ---- Ingresos ----

        private void CargarIngresos()
        {
            try
            {
                var lista = finanzasBLL.GetIngresosArtista(Fecha(txtDesdeIng.Text), Fecha(txtHastaIng.Text));
                litTotalNeto.Text = lista.Sum(x => x.Monto).ToString("C2");
                gvIngresos.DataSource = lista;
                gvIngresos.DataBind();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        protected void btnFiltrarIng_Click(object sender, EventArgs e) { gvIngresos.PageIndex = 0; CargarIngresos(); }

        protected void btnLimpiarIng_Click(object sender, EventArgs e)
        {
            RestaurarFechas();
            gvIngresos.PageIndex = 0;
            CargarIngresos();
        }

        protected void gvIngresos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvIngresos.PageIndex = e.NewPageIndex;
            CargarIngresos();
        }

        // ---- Suscripciones ----

        private void CargarSubs()
        {
            try
            {
                //gvSubs.DataSource = finanzasBLL.GetPagosSuscripcion(Fecha(txtDesdeSub.Text), Fecha(txtHastaSub.Text));
                gvSubs.DataSource = MovimientosSub();
                gvSubs.DataBind();
            }
            catch (Exception ex) { MostrarError(ex.Message); }
        }

        protected void btnFiltrarSub_Click(object sender, EventArgs e) { gvSubs.PageIndex = 0; CargarSubs(); }

        protected void btnLimpiarSub_Click(object sender, EventArgs e)
        {
            RestaurarFechas();
            gvSubs.PageIndex = 0;
            CargarSubs();
        }

        protected void gvSubs_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSubs.PageIndex = e.NewPageIndex;
            CargarSubs();
        }

        // ===================== Helpers de las grillas =====================

        // Negativo = salió dinero, positivo = entró
        protected string FormatoMonto(object monto)
        {
            decimal m = Convert.ToDecimal(monto);
            string texto = (m < 0 ? "− " : "+ ") + Math.Abs(m).ToString("C2");
            return "<strong style='color:" + (m < 0 ? "#DC2626" : "#16A34A") + ";'>" + texto + "</strong>";
        }

        protected string Medio(object medio)
        {
            string m = medio as string;
            if (string.IsNullOrEmpty(m)) return "—";
            string mTraducido = Traducir(m);
            return mTraducido != m ? mTraducido : (m == "TarjetaCredito" ? Traducir("Tarjeta de crédito") : m == "TarjetaDebito" ? Traducir("Tarjeta de débito") : Server.HtmlEncode(m));
        }

        protected string Vigencia(object item)
        {
            var m = (MovimientoFinancieroBE)item;
            return m.VigenteDesde.Value.ToString("dd/MM/yyyy") + " – " + m.VigenteHasta.Value.ToString("dd/MM/yyyy");
        }

        protected string EstadoSub(object item)
        {
            var m = (MovimientoFinancieroBE)item;
            if (m.ReembolsoId.HasValue) return Traducir("Reembolsado");
            if (_estados == null) _estados = suscripcionBLL.GetEstadosPorPago();

            string estado;
            if (m.PagoId.HasValue && _estados.TryGetValue(m.PagoId.Value, out estado)
                && estado == EstadoSuscripcion.Reembolsada)
                return Traducir("Reembolsada");

            if (m.VigenteHasta <= DateTime.Now) return Traducir("Vencida");
            if (m.VigenteDesde > DateTime.Now) return Traducir("Programada");
            return Traducir("Vigente");
        }

        // Botón "PDF": el PDF recién se genera cuando el usuario hace clic (lo resuelve Comprobante.ashx)
        protected string BotonComprobante(object item)
        {
            var m = (MovimientoFinancieroBE)item;
            string url = null;

            if (m.ReembolsoId.HasValue)
                url = "Comprobante.ashx?tipo=reemsus&id=" + m.ReembolsoId.Value;
            else if (m.TransaccionId.HasValue)
                url = "Comprobante.ashx?tipo=trx&id=" + m.TransaccionId.Value;
            else if (m.PagoId.HasValue)
                url = "Comprobante.ashx?tipo=factura&id=" + m.PagoId.Value;

            if (url == null) return "—";

            string textoBoton = Traducir("Descargar PDF");
            return "<a href='" + url + "' target='_blank' rel='noopener' class='sa-btn-secondary' " +
                   "style='display:inline-block;width:auto;padding:6px 12px;font-size:12px;text-decoration:none;'>" + textoBoton + "</a>";
        }

        // Propiedad pública para evaluar el acceso desde el ASPX
        public bool PuedeVerReportes
        {
            get
            {
                try
                {
                    return new ReporteBLL().PuedeAcceder();
                }
                catch
                {
                    return false; // Por seguridad ante cualquier error de BD o sesión
                }
            }
        }

        // Evento para redirigir a la página de reportes
        protected void btnReportesArtista_Click(object sender, EventArgs e)
        {
            if (PuedeVerReportes)
            {
                Response.Redirect("Reportes.aspx", false);
            }
        }
    }
}