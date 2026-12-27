using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class BuscarServicios : BasePage
    {
        private ServicioBLL servicioBLL = new ServicioBLL();

        // El catálogo es público para exploración, por lo que la patente requerida a nivel de página 
        // puede omitirse o ajustarse, pero mantenemos la lógica de control fina por botones.
        protected override Patente? PatenteRequerida => null;

        // Servicio mostrado en el detalle (para el botón "Solicitar Contratación" del panel)
        private int ServicioDetalleId
        {
            get { return ViewState["ServicioDetalleId"] == null ? 0 : (int)ViewState["ServicioDetalleId"]; }
            set { ViewState["ServicioDetalleId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    var dvBll = new DigitoVerificadorBLL();
                    if (dvBll.HayInconsistencias())
                    {
                        Response.Redirect("~/Mantenimiento.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }
                catch (Exception)
                {
                    // Si falla la conexión porque la BD no existe o no está accesible,
                    // redirigimos a Mantenimiento en vez de romper con excepción no manejada.
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                ddlCategoria.Items.Add(new ListItem("Todas", ""));
                foreach (var c in ListadoServicios.Categorias)
                {
                    // Traducimos cada categoría si existe en el JSON, sino mantiene el original
                    string categoriaTraducida = Traducir(c);
                    ddlCategoria.Items.Add(new ListItem(categoriaTraducida, c));
                }
                /*foreach (var c in ListadoServicios.Categorias)
                    ddlCategoria.Items.Add(new ListItem(c, c));*/

                // Por defecto se muestra el catálogo completo
                Buscar();
            }
        }

        // Método auxiliar evaluado tanto en el Repeater como en el Detalle
        protected bool PuedeContratar()
        {
            // Si no está logueado, puede ver el botón (al hacer clic se le pedirá iniciar sesión)
            if (!SessionManager.IsLogged) return false;

            // Si está logueado, solo se muestra si tiene la patente de cliente (SolicitarPedido)
            return SessionManager.HasPatente(Patente.SolicitarPedido);
        }

        private void Buscar()
        {
            pnlDetalle.Visible = false;

            // ERR035: criterios inválidos
            if (!TryLeerPrecio(txtPrecioMin.Text, out decimal? min) ||
                !TryLeerPrecio(txtPrecioMax.Text, out decimal? max))
            {
                MostrarError("Los criterios ingresados contienen información inválida o incompleta.");
                return;
            }

            try
            {
                List<ServicioBE> servicios = servicioBLL.Buscar(
                    txtBuscar.Text.Trim(),
                    ddlCategoria.SelectedValue,
                    min,
                    max);

                rptServicios.DataSource = servicios;
                rptServicios.DataBind();

                // ERR030: sin resultados
                pnlVacio.Visible = servicios.Count == 0;
                lblError.Visible = false;
            }
            catch (ApplicationException)
            {
                // ERR029: falla de consulta
                MostrarError("Se produjo un error al consultar el catálogo de servicios.");
            }
            catch (Exception ex)
            {
                // Validaciones de la BLL (ej: precio mínimo mayor al máximo)
                MostrarError(ex.Message);
            }
        }

        private bool TryLeerPrecio(string texto, out decimal? valor)
        {
            valor = null;

            if (string.IsNullOrWhiteSpace(texto))
                return true; // filtro vacío = sin filtro

            if (decimal.TryParse(texto.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal d) && d >= 0)
            {
                valor = d;
                return true;
            }

            return false;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            ddlCategoria.SelectedIndex = 0;
            txtPrecioMin.Text = string.Empty;
            txtPrecioMax.Text = string.Empty;
            Buscar();
        }

        protected void rptServicios_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Detalle" && e.CommandName != "Contratar") return;

            int servicioId = int.Parse(e.CommandArgument.ToString());

            try
            {
                // Solo devuelve el servicio si sigue activo (puede haber sido dado de baja mientras tanto)
                var servicio = servicioBLL.GetDetalle(servicioId);
                if (servicio == null)
                {
                    MostrarError("El servicio seleccionado ya no está disponible.");
                    Buscar();
                    return;
                }

                if (e.CommandName == "Detalle")
                    MostrarDetalle(servicio);
                else
                    Contratar(servicio.ServicioId);
            }
            catch (Exception)
            {
                MostrarError("Se produjo un error al consultar el catálogo de servicios.");
            }
        }

        private void MostrarDetalle(ServicioBE s)
        {
            ServicioDetalleId = s.ServicioId;

            litDetTitulo.Text = s.Titulo;
            litDetCategoria.Text = Traducir(s.Categoria);
            litDetDescripcion.Text = s.Descripcion;
            litDetPrecio.Text = s.PrecioBase.ToString("C2");
            litDetDias.Text = Dias(s.TiempoEstimadoDias);

            lnkArtista.Text = Server.HtmlEncode(s.NombreArtista ?? Traducir("Ver artista"));
            lnkArtista.NavigateUrl = "PerfilArtista.aspx?id=" + s.ArtistaId;

            // Controlar la visibilidad del botón de contratación en el panel de detalle
            btnContratarDetalle.Visible = PuedeContratar();

            pnlDetalle.Visible = true;
            lblError.Visible = false;
        }

        protected void btnContratarDetalle_Click(object sender, EventArgs e)
        {
            if (ServicioDetalleId > 0)
                Contratar(ServicioDetalleId);
        }

        protected void btnCerrarDetalle_Click(object sender, EventArgs e)
        {
            pnlDetalle.Visible = false;
        }

        private void Contratar(int servicioId)
        {
            // Si el usuario no está logueado, lo mandamos al Login de forma amigable
            if (!SessionManager.IsLogged)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            // Si está logueado pero por alguna razón es artista, la base page de SolicitarPedido lo bloqueará,
            // pero con el botón oculto evitamos que llegue de forma natural.
            Response.Redirect("SolicitarPedido.aspx?servicioId=" + servicioId, false);
        }

        // ===== Helpers de formato para el aspx =====

        protected string Resumir(object descripcion)
        {
            string d = descripcion == null ? "" : descripcion.ToString();
            return d.Length <= 100 ? d : d.Substring(0, 100) + "...";
        }

        protected string Dias(object dias)
        {
            if (dias == null || dias == DBNull.Value)
                return Traducir("Plazo a convenir");

            int cantidad = Convert.ToInt32(dias);
            return cantidad + " " + (cantidad == 1 ? Traducir("día") : Traducir("días"));
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            // Usamos TraducirError para procesar correctamente mensajes controlados o excepciones
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }
    }
}
