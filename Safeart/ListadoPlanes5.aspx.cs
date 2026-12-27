using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class ListadoPlanes5 : BasePage
    {
        private PlanSuscripcionBLL planBLL = new PlanSuscripcionBLL();

        // Ajustar al nombre real de tu enum de patentes
        protected override Patente? PatenteRequerida => Patente.GestionPlanes;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlEstado.Items.Add(new ListItem("Todos", ""));
                ddlEstado.Items.Add(new ListItem("Activos", "1"));
                ddlEstado.Items.Add(new ListItem("Inactivos", "0"));

                // Mensaje de éxito que viene del formulario (alta/modificación)
                if (Session["MsgExito"] != null)
                {
                    MostrarExito(Session["MsgExito"].ToString());
                    Session.Remove("MsgExito");
                }

                CargarPlanes();
            }
        }

        private void CargarPlanes()
        {
            try
            {
                List<PlanSuscripcionBE> planes = planBLL.GetAll();

                if (ddlEstado.SelectedValue == "1")
                    planes = planes.Where(p => p.Activo).ToList();
                else if (ddlEstado.SelectedValue == "0")
                    planes = planes.Where(p => !p.Activo).ToList();

                gvPlanes.DataSource = planes;
                gvPlanes.DataBind();
            }
            catch (Exception)
            {
                MostrarError("Se produjo un error al consultar los planes de suscripción.");
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarPlanes();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            // Sin parámetros: modo Alta
            Response.Redirect("FormPlan.aspx", false);
        }

        protected void gvPlanes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Modificar" && e.CommandName != "Desactivar") return;

            int planId = int.Parse(e.CommandArgument.ToString());

            try
            {
                if (e.CommandName == "Modificar")
                {
                    Response.Redirect($"FormPlan.aspx?id={planId}", false);
                }
                else
                {
                    // Baja lógica + DV + bitácora dentro de la BLL.
                    // Las suscripciones vigentes NO se tocan: siguen hasta su vencimiento.
                    planBLL.Desactivar(planId);

                    MostrarExito("El plan fue desactivado. Las suscripciones vigentes se mantienen hasta su vencimiento.");
                    CargarPlanes();
                }
            }
            catch (Exception ex)
            {
                // Incluye la regla de plan protegido (único plan activo)
                MostrarError(ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            lblError.Visible = false;
            lblExito.Text = Server.HtmlEncode(Traducir(mensaje));
            lblExito.Visible = true;
        }
    }
}
