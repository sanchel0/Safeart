using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class ListadoServicios : BasePage
    {
        private ServicioBLL servicioBLL = new ServicioBLL();

        // Ajustar al nombre real de tu enum de patentes
        protected override Patente? PatenteRequerida => Patente.GestionServicios;
        protected string ScriptConfirmarEliminar
        {
            get
            {
                string msg = Traducir("¿Está seguro de que desea dar de baja este servicio?")
                                .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return saConfirmar(this, '" + msg + "');";
            }
        }
        // Categorías compartidas con FormServicio
        public static readonly string[] Categorias = { "Ilustración", "Diseño Gráfico", "Logo", "Otro" };

        protected void Page_Load(object sender, EventArgs e)
        {
            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");

            TraducirGrilla();

            if (!IsPostBack)
            {
                ddlFiltroCategoria.Items.Add(new ListItem(Traducir("Todas"), ""));
                foreach (var c in Categorias)
                    ddlFiltroCategoria.Items.Add(new ListItem(Traducir(c), c));

                // Mensaje de éxito que viene del formulario (alta/modificación)
                if (Session["MsgExito"] != null)
                {
                    MostrarExito(Session["MsgExito"].ToString());
                    Session.Remove("MsgExito");
                }

                CargarServicios();
            }
        }

        private void TraducirGrilla()
        {
            gvServicios.EmptyDataText = Traducir("No se encontraron servicios que coincidan con los criterios ingresados.");
                gvServicios.Columns[0].HeaderText = Traducir("Título");
                gvServicios.Columns[1].HeaderText = Traducir("Categoría");
                gvServicios.Columns[2].HeaderText = Traducir("Precio Base");
                gvServicios.Columns[3].HeaderText = Traducir("Días estimados");
                gvServicios.Columns[4].HeaderText = Traducir("Estado");
                gvServicios.Columns[5].HeaderText = Traducir("Acciones");
        }

        // Ajustar a cómo obtenés el usuario logueado en tu SessionManager
        private int ObtenerArtistaId()
        {
            return SessionManager.User.ID;
        }

        private void CargarServicios()
        {
            try
            {
                List<ServicioBE> servicios = servicioBLL.GetByArtista(ObtenerArtistaId());

                // Filtros
                if (!string.IsNullOrEmpty(ddlFiltroCategoria.SelectedValue))
                    servicios = servicios.Where(s => s.Categoria == ddlFiltroCategoria.SelectedValue).ToList();

                if (decimal.TryParse(txtPrecioMin.Text.Trim(), out decimal min))
                    servicios = servicios.Where(s => s.PrecioBase >= min).ToList();

                if (decimal.TryParse(txtPrecioMax.Text.Trim(), out decimal max))
                    servicios = servicios.Where(s => s.PrecioBase <= max).ToList();

                gvServicios.DataSource = servicios;
                gvServicios.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError("Error al consultar los servicios: ") + TraducirError(ex.Message));
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarServicios();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            ddlFiltroCategoria.SelectedIndex = 0;
            txtPrecioMin.Text = string.Empty;
            txtPrecioMax.Text = string.Empty;
            CargarServicios();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            // Sin parámetros: modo Alta
            Response.Redirect("FormServicio.aspx", false);
        }

        protected void gvServicios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Modificar" && e.CommandName != "Eliminar" && e.CommandName != "Activar") return;

            int servicioId = int.Parse(e.CommandArgument.ToString());

            try
            {
                var servicio = servicioBLL.GetById(servicioId);
                if (servicio == null || servicio.ArtistaId != ObtenerArtistaId())
                {
                    MostrarError(TraducirError("El servicio seleccionado no existe o no le pertenece."));
                    return;
                }

                if (e.CommandName == "Modificar")
                {
                    Response.Redirect($"FormServicio.aspx?id={servicioId}", false);
                }
                else if (e.CommandName == "Eliminar")
                {
                    servicioBLL.Delete(servicioId); // Pone Activo = 0
                    MostrarExito(Traducir("El servicio fue dado de baja correctamente."));
                    CargarServicios();
                }
                else if (e.CommandName == "Activar")
                {
                    // Aquí puedes llamar a un método en tu BLL que vuelva a poner Activo = 1
                    servicioBLL.Activar(servicioId);
                    MostrarExito(Traducir("El servicio fue activado correctamente."));
                    CargarServicios();
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError("Error al procesar la operación: ") + TraducirError(ex.Message));
            }
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            lblError.Visible = false;
            lblExito.Text = Server.HtmlEncode(mensaje);
            lblExito.Visible = true;
        }
    }
}
