using BE;
using BLL;
using Services;
using System;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class SolicitarPedido : BasePage
    {
        private ServicioBLL servicioBLL = new ServicioBLL();
        private PedidoBLL pedidoBLL = new PedidoBLL();

        // Patente exclusiva del rol Cliente (el artista NO debe tenerla)
        protected override Patente? PatenteRequerida => Patente.SolicitarPedido;

        // El id viaja en la URL: SolicitarPedido.aspx?servicioId=5 (se mantiene en los postbacks)
        private int ServicioIdActual
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["servicioId"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (ServicioIdActual == 0)
            {
                Response.Redirect("BuscarServicios.aspx", false);
                return;
            }
            rfvDescripcion.ErrorMessage = Traducir("La descripción es obligatoria.");
            cvLargo.ErrorMessage = Traducir("La descripción no puede superar los 1000 caracteres.");
            CargarResumenServicio();
        }

        private void CargarResumenServicio()
        {
            try
            {
                // Solo devuelve el servicio si él y su artista siguen activos
                ServicioBE servicio = servicioBLL.GetDetalle(ServicioIdActual);

                if (servicio == null)
                {
                    MostrarNoDisponible(Traducir("El servicio seleccionado ya no está disponible."));
                    return;
                }

                litTitulo.Text = Server.HtmlEncode(servicio.Titulo);
                litCategoria.Text = Server.HtmlEncode(Traducir(servicio.Categoria));
                litArtista.Text = Server.HtmlEncode(servicio.NombreArtista);
                litPrecio.Text = servicio.PrecioBase.ToString("C2");
                litDias.Text = servicio.TiempoEstimadoDias.HasValue
                    ? servicio.TiempoEstimadoDias.Value + " " + Traducir("días")
                    : Traducir("A convenir");

                pnlFormulario.Visible = true;
            }
            catch (Exception)
            {
                MostrarNoDisponible(Traducir("Se produjo un error al consultar el servicio."));
            }
        }

        protected void cvLargo_ServerValidate(object source, ServerValidateEventArgs args)
        {
            args.IsValid = (args.Value ?? "").Trim().Length <= 1000;
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // La BLL valida (rol Cliente, servicio activo, longitud), copia el precio,
                // crea el pedido en PendienteAceptacion, calcula el DVH y registra en bitácora
                pedidoBLL.Solicitar(ServicioIdActual, txtDescripcion.Text);

                Session["MsgExito"] = Traducir("Su solicitud fue enviada. El artista debe aceptarla para que pueda realizar el pago.");
                Response.Redirect("MisPedidos.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("BuscarServicios.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            // Usamos TraducirError para procesar correctamente mensajes controlados o excepciones
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }

        // Error al cargar: se oculta el formulario y se ofrece volver
        private void MostrarNoDisponible(string mensaje)
        {
            pnlFormulario.Visible = false;
            pnlVolver.Visible = true;
            MostrarError(mensaje);
        }
    }
}