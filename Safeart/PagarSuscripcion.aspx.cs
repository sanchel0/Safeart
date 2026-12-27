using BE;
using BLL;
using Services;
using System;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace Safeart
{
    public partial class PagarSuscripcion : BasePage
    {
        private SuscripcionBLL suscripcionBLL = new SuscripcionBLL();
        private PagoBLL pagoBLL = new PagoBLL();
        private CheckoutFacade checkout = new CheckoutFacade();

        protected override Patente? PatenteRequerida => Patente.PagarPlan;

        // PagarSuscripcion.aspx?planId=2
        private int PlanId
        {
            get
            {
                // 1. Intentamos leerlo del ViewState por si ya se hizo un PostBack anterior
                if (ViewState["PlanId"] != null)
                {
                    return Convert.ToInt32(ViewState["PlanId"]);
                }

                // 2. Si no está en el ViewState, lo leemos de la URL por primera vez
                int id;
                if (int.TryParse(Request.QueryString["planId"], out id))
                {
                    ViewState["PlanId"] = id; // Lo guardamos para que sobreviva a los PostBacks
                    return id;
                }

                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Si entra sin plan y no hay rastro en ViewState, lo devolvemos
            if (PlanId == 0)
            {
                Response.Redirect("MisFinanzas.aspx", true);
                return;
            }

            if (IsPostBack) return;

            int pagoOk;
            if (int.TryParse(Request.QueryString["ok"], out pagoOk) && MostrarExito(pagoOk))
                return;

            try
            {
                CargarResumen();
            }
            catch (Exception ex)
            {
                MostrarNoDisponible(ex.Message);
            }
        }

        private void CargarResumen()
        {
            try
            {
                PlanSuscripcionBE plan = suscripcionBLL.GetPlanAContratar(PlanId);
                ResumenCobroBE resumen = suscripcionBLL.GetResumenCobro(plan);

                DateTime inicio, fin;
                suscripcionBLL.CalcularVigencia(out inicio, out fin);

                litPlan.Text = Server.HtmlEncode(plan.Nombre);
                litNeto.Text = resumen.Neto.ToString("C2");
                litIva.Text = resumen.Iva.ToString("C2");
                litMonto.Text = resumen.Total.ToString("C2");
                litVigencia.Text = inicio.ToString("dd/MM/yyyy") + " " + Traducir("al") + " " + fin.ToString("dd/MM/yyyy");
                pnlFormulario.Visible = true;
            }
            catch (Exception ex)
            {
                MostrarNoDisponible(ex.Message);
            }
        }

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                ResultadoCheckout r = checkout.PagarSuscripcion(PlanId, ddlMedio.SelectedValue, txtNumero.Text, txtTitular.Text, txtVencimiento.Text, txtCvv.Text);

                Session["MailComprobante_" + r.PagoId] = r.FacturaEnviadaPorMail;
                Response.Redirect("PagarSuscripcion.aspx?planId=" + PlanId + "&ok=" + r.PagoId, false);
                /*string medio = ddlMedio.SelectedValue;
                string numero = Regex.Replace(txtNumero.Text, @"[\s\-]", "");

                // 1. BLL: formato de la tarjeta (no escribe nada)
                pagoBLL.ValidarDatosTarjeta(medio, txtNumero.Text, txtTitular.Text, txtVencimiento.Text, txtCvv.Text);

                // 2. Monto real con IVA
                PlanSuscripcionBE plan = suscripcionBLL.GetPlanAContratar(PlanId);
                ResumenCobroBE resumen = suscripcionBLL.GetResumenCobro(plan);

                // 3. Pasarela
                RespuestaPago respuesta;
                try
                {
                    respuesta = new PasarelaService().ProcesarPago(medio, numero, resumen.Total);
                }
                catch (CertificadoPlataformaException ex) { throw new Exception(ex.Message); }
                catch (Exception)
                {
                    throw new Exception("No se pudo comunicar con la pasarela de pagos. Intente nuevamente.");
                }

                // 4. Persistir (pago + suscripción + factura)
                int pagoId = suscripcionBLL.RegistrarPago(PlanId, medio, respuesta.Estado, respuesta.Monto);
                EnviarFactura(pagoId);
                Response.Redirect("PagarSuscripcion.aspx?planId=" + PlanId + "&ok=" + pagoId, false);*/
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
            finally
            {
                txtNumero.Text = string.Empty;
                txtCvv.Text = string.Empty;
            }
        }

        private void EnviarFactura(int pagoId)
        {
            bool enviado = false;
            try { new FacturaBLL().EnviarFactura(pagoId); enviado = true; }
            catch (Exception) { }
            Session["MailComprobante_" + pagoId] = enviado;
        }

        /*private void EnviarComprobante(int pagoId)
        {
            // El pago YA está hecho: si el mail falla no se revierte nada, solo cambia el texto del modal
            bool enviado = false;
            try { new ComprobanteBLL().EnviarComprobantePago(pagoId); enviado = true; }
            catch (Exception) { }
            Session["MailComprobante_" + pagoId] = enviado;
        }*/

        private bool MostrarExito(int pagoId)
        {
            try
            {
                FacturaBE f = new FacturaBLL().GetReciente(pagoId);
                if (!f.SuscripcionId.HasValue) return false;   // tiene que ser de suscripción

                pnlFormulario.Visible = false;
                litMsgPrincipal.Text = Traducir("Tu suscripción fue activada.");
                litMsgCorreo.Text = (Session["MailComprobante_" + pagoId] as bool? ?? false)
    ? Traducir("Te enviamos tu factura en PDF a tu correo.") + " "
    : Traducir("No pudimos enviarte la factura por correo, pero podés descargarla desde acá.") + " ";
                lnkComprobante.NavigateUrl = "~/Comprobante.ashx?tipo=factura&id=" + pagoId;
                lnkVolverExito.NavigateUrl = "~/MisFinanzas.aspx";
                lnkVolverExito.Text = Traducir("Volver a Mis Finanzas");
                pnlExito.Visible = true;

                ScriptManager.RegisterStartupScript(this, GetType(), "bloquearAtras",
                    "history.pushState(null, '', location.href);" +
                    "window.onpopstate = function () { window.location.replace('MisFinanzas.aspx'); };",
                    true);

                return true;
            }
            catch (Exception) { return false; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("MisFinanzas.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarNoDisponible(string mensaje)
        {
            pnlFormulario.Visible = false;
            pnlVolver.Visible = true;
            // Traducimos el mensaje de error recibido
            MostrarError(TraducirError(mensaje));
        }
    }
}