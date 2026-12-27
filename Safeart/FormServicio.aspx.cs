using BE;
using BLL;
using Services;
using System;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class FormServicio : BasePage
    {
        private ServicioBLL servicioBLL = new ServicioBLL();
        private static readonly CultureInfo AR = new CultureInfo("es-AR");

        // Ajustar al nombre real de tu enum de patentes
        protected override Patente? PatenteRequerida => Patente.GestionServicios;

        // Id del servicio en edición (0 = alta). Se guarda en ViewState para el postback.
        private int ServicioIdActual
        {
            get { return ViewState["ServicioId"] == null ? 0 : (int)ViewState["ServicioId"]; }
            set { ViewState["ServicioId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bool res = new DigitoVerificadorBLL().HayInconsistencias();
                if (res)
                {
                    Response.Redirect("~/Mantenimiento.aspx", false);
                    Context.ApplicationInstance.CompleteRequest(); // Importante para cortar la ejecución actual
                    return;
                }

                CargarAvisoComision();
                ddlCategoria.Items.Add(new ListItem("-- Seleccione --", ""));
                foreach (var c in ListadoServicios.Categorias)
                    ddlCategoria.Items.Add(new ListItem(c, c));

                string idQuery = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(idQuery) && int.TryParse(idQuery, out int id))
                {
                    // ==========================================
                    // MODO EDICIÓN / MODIFICACIÓN
                    // ==========================================
                    litTituloForm.Text = Traducir("Modificar Servicio");
                    CargarDatosServicio(id);
                }
                else
                {
                    // ==========================================
                    // MODO ALTA / NUEVO
                    // ==========================================
                    litTituloForm.Text = Traducir("Registrar Nuevo Servicio");
                    ServicioIdActual = 0;
                }
            }
        }

        private void CargarAvisoComision()
        {
            try
            {
                ComisionBE c = new ComisionBLL().GetComisionActiva();
                if (c == null) { pnlComision.Visible = false; return; }

                hfComision.Value = c.Porcentaje.ToString(CultureInfo.InvariantCulture);
                litAvisoComision.Text = Server.HtmlEncode(string.Format(
                    Traducir("Al completarse el pedido, SafeArt descuenta la comisión vigente de la plataforma (actualmente {0}%) del monto que se te libera, por lo que no recibirás el precio completo que publiques. El cliente abona además el IVA ({1}%), que no forma parte de tu ingreso."),
                    c.Porcentaje.ToString("0.##", AR), FacturaBLL.AlicuotaIva.ToString("0.##", AR)));
                pnlComision.Visible = true;
            }
            catch (Exception) { pnlComision.Visible = false; }   // el aviso nunca debe romper el formulario
        }

        // Ajustar a cómo obtenés el usuario logueado en tu SessionManager
        private int ObtenerArtistaId()
        {
            return SessionManager.User.ID;
        }

        private void CargarDatosServicio(int id)
        {
            var servicio = servicioBLL.GetById(id);

            // Debe existir y pertenecer al artista logueado
            if (servicio == null || servicio.ArtistaId != ObtenerArtistaId())
            {
                Response.Redirect("ListadoServicios.aspx", false);
                return;
            }

            ServicioIdActual = servicio.ServicioId;
            txtTitulo.Text = servicio.Titulo;
            ddlCategoria.SelectedValue = servicio.Categoria;
            txtDescripcion.Text = servicio.Descripcion;
            txtPrecio.Text = servicio.PrecioBase.ToString("0.00");
            txtTiempo.Text = servicio.TiempoEstimadoDias?.ToString() ?? string.Empty;
            chkActivo.Checked = servicio.Activo;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // Validaciones de formato que no cubren los validators
                if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) || precio <= 0)
                {
                    MostrarError(Traducir("El precio base debe ser un número mayor a cero."));
                    return;
                }

                int? tiempo = null;
                if (!string.IsNullOrWhiteSpace(txtTiempo.Text))
                {
                    if (!int.TryParse(txtTiempo.Text.Trim(), out int dias) || dias <= 0)
                    {
                        MostrarError(Traducir("El tiempo estimado debe ser un número entero de días mayor a cero."));
                        return;
                    }
                    tiempo = dias;
                }

                if (txtDescripcion.Text.Trim().Length > 500)
                {
                    MostrarError(Traducir("La descripción no puede superar los 500 caracteres."));
                    return;
                }

                var servicio = new ServicioBE
                {
                    ServicioId = ServicioIdActual,
                    ArtistaId = ObtenerArtistaId(),
                    Titulo = txtTitulo.Text.Trim(),
                    Categoria = ddlCategoria.SelectedValue,
                    Descripcion = txtDescripcion.Text.Trim(),
                    PrecioBase = precio,
                    TiempoEstimadoDias = tiempo,
                    Activo = chkActivo.Checked
                };

                // La BLL se encarga de FechaCreacion, DVH y bitácora
                if (ServicioIdActual == 0)
                {
                    servicioBLL.Insert(servicio);
                    Session["MsgExito"] = Traducir("El servicio fue registrado correctamente.");
                }
                else
                {
                    servicioBLL.Update(servicio);
                    Session["MsgExito"] = Traducir("El servicio fue modificado correctamente.");
                }

                Response.Redirect("ListadoServicios.aspx", false);
            }
            catch (Exception ex)
            {
                string mensajeTraducido = TraducirError(ex.Message);
                MostrarError(TraducirError(mensajeTraducido));
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoServicios.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
