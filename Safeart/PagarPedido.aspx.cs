using BE;
using BLL;
using Services;
using System;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace Safeart
{
    public partial class PagarPedido : BasePage
    {
        private PagoBLL pagoBLL = new PagoBLL();
        private CheckoutFacade checkout = new CheckoutFacade();

        protected override Patente? PatenteRequerida => Patente.PagarPedido;

        private int PedidoId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["id"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ConfigurarBotonPagar();

            if (IsPostBack) return;

            if (PedidoId == 0)
            {
                Response.Redirect("MisPedidos.aspx", false);
                return;
            }

            // Vuelta del pago: ?id=X&ok=<pagoId>. Se valida; si no corresponde, se ignora.
            int pagoOk;
            if (int.TryParse(Request.QueryString["ok"], out pagoOk) && MostrarExito(pagoOk))
                return;

            CargarResumen();
        }

        private void ConfigurarBotonPagar()
        {
            string procesando = HttpUtility.JavaScriptStringEncode(Traducir("Procesando..."));
            btnPagar.OnClientClick =
                "if (typeof(Page_ClientValidate) == 'function' && !Page_ClientValidate()) { return false; } " +
                "this.disabled = true; this.value = '" + procesando + "';";
        }

        private void CargarResumen()
        {
            try
            {
                PedidoBE pedido = pagoBLL.GetPedidoAPagar(PedidoId);
                ResumenCobroBE resumen = pagoBLL.GetResumenCobro(pedido);

                litServicio.Text = Server.HtmlEncode(pedido.TituloServicio);
                litPedidoId.Text = pedido.PedidoId.ToString();
                litArtista.Text = Server.HtmlEncode(pedido.ArtistaUsername);
                litNeto.Text = resumen.Neto.ToString("C2");
                litIva.Text = resumen.Iva.ToString("C2");
                litMonto.Text = resumen.Total.ToString("C2");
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
                ResultadoCheckout r = checkout.PagarPedido(PedidoId, ddlMedio.SelectedValue, txtNumero.Text, txtTitular.Text, txtVencimiento.Text, txtCvv.Text);

                Session["MailComprobante_" + r.PagoId] = r.FacturaEnviadaPorMail;
                Response.Redirect("PagarPedido.aspx?id=" + PedidoId + "&ok=" + r.PagoId, false);
                /*string medio = ddlMedio.SelectedValue;
                string numero = Regex.Replace(txtNumero.Text, @"[\s\-]", "");

                // 1. BLL: validar formato (no escribe nada)
                pagoBLL.ValidarDatosTarjeta(medio, txtNumero.Text, txtTitular.Text, txtVencimiento.Text, txtCvv.Text);

                // 2. Monto real con IVA (nunca el de la página)
                PedidoBE pedido = pagoBLL.GetPedidoAPagar(PedidoId);
                ResumenCobroBE resumen = pagoBLL.GetResumenCobro(pedido);

                // 3. Pasarela
                RespuestaPago respuesta;
                try
                {
                    respuesta = new PasarelaService().ProcesarPago(medio, numero, resumen.Total);
                }
                catch (CertificadoPlataformaException ex)
                {
                    throw new Exception(ex.Message);
                }
                catch (Exception)
                {
                    throw new Exception("No se pudo comunicar con la pasarela de pagos. Intente nuevamente.");
                }

                // 4. Persistir (pago + escrow + factura)
                int pagoId = pagoBLL.RegistrarResultadoPago(PedidoId, medio, respuesta.Estado, respuesta.Monto);
                EnviarFactura(pagoId);
                Response.Redirect("PagarPedido.aspx?id=" + PedidoId + "&ok=" + pagoId, false);*/
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
            finally
            {
                // La tarjeta nunca debe volver a la página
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
                /*ComprobanteBE c = new ComprobanteBLL().GetPagoReciente(pagoId);   // propio y reciente
                if (c.PedidoId != PedidoId) return false;                          // y de ESTE pedido

                pnlFormulario.Visible = false;     // el formulario deja de existir para el usuario
                litMsgPrincipal.Text = Traducir("El dinero quedó retenido y el artista ya puede comenzar a trabajar.");

                litMsgCorreo.Text = (Session["MailComprobante_" + pagoId] as bool? ?? false)
                    ? Traducir("Te enviamos un resumen con el comprobante en PDF a tu correo. ")
                    : Traducir("No pudimos enviarte el comprobante por correo, pero podés descargarlo desde acá. ");
                
                lnkComprobante.NavigateUrl = "~/Comprobante.ashx?tipo=pago&id=" + pagoId;*/

                FacturaBE f = new FacturaBLL().GetReciente(pagoId);   // propia y reciente
                if (f.PedidoId != PedidoId) return false;              // y de ESTE pedido

                pnlFormulario.Visible = false;
                litMsgPrincipal.Text = Traducir("El dinero quedó retenido y el artista ya puede comenzar a trabajar.");
                litMsgCorreo.Text = (Session["MailComprobante_" + pagoId] as bool? ?? false)
    ? Traducir("Te enviamos tu factura en PDF a tu correo.") + " "
    : Traducir("No pudimos enviarte la factura por correo, pero podés descargarla desde acá.") + " ";

                lnkComprobante.NavigateUrl = "~/Comprobante.ashx?tipo=factura&id=" + pagoId;
                lnkVolverExito.NavigateUrl = "~/DetallePedido.aspx?id=" + PedidoId;
                lnkVolverExito.Text = Traducir("Volver al pedido");
                pnlExito.Visible = true;

                ScriptManager.RegisterStartupScript(this, GetType(), "bloquearAtras",
                    "history.pushState(null, '', location.href);" +
                    "window.onpopstate = function () { window.location.replace('DetallePedido.aspx?id=" + PedidoId + "'); };",
                    true);

                return true;
            }
            catch (Exception) { return false; }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("DetallePedido.aspx?id=" + PedidoId, false);
        }

        private void MostrarError(string mensaje)
        {
            // Usamos TraducirError para procesar mensajes de negocio o excepciones controladas
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }

        private void MostrarNoDisponible(string mensaje)
        {
            pnlFormulario.Visible = false;
            pnlVolver.Visible = true;
            MostrarError(mensaje);
        }
    }
}