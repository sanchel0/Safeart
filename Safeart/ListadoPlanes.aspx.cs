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
    public partial class ListadoPlanes : BasePage
    {
        private PlanSuscripcionBLL planBLL = new PlanSuscripcionBLL();
        protected override Patente? PatenteRequerida => Patente.GestionPlanes;

        protected string ScriptConfirmarDesactivar
        {
            get
            {
                string msg = Traducir("¿Confirma la desactivación de este plan?")
                    .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return confirm('" + msg + "');";
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            TraducirControles();

            if (!IsPostBack)
            {
                ddlEstado.Items.Add(new ListItem(Traducir("Todos"), ""));
                ddlEstado.Items.Add(new ListItem(Traducir("Activos"), "1"));
                ddlEstado.Items.Add(new ListItem(Traducir("Inactivos"), "0"));

                if (Session["MsgExito"] != null)
                {
                    MostrarExito(Session["MsgExito"].ToString());
                    Session.Remove("MsgExito");
                }

                CargarPlanes();
            }
        }

        private void TraducirControles()
        {
            gvPlanes.EmptyDataText = Traducir("No existen planes registrados.");

            if (gvPlanes.Columns.Count >= 5)
            {
                gvPlanes.Columns[0].HeaderText = Traducir("Nombre del Plan");
                gvPlanes.Columns[1].HeaderText = Traducir("Beneficios / Características");
                gvPlanes.Columns[2].HeaderText = Traducir("Precio Mensual");
                gvPlanes.Columns[3].HeaderText = Traducir("Estado");
                gvPlanes.Columns[4].HeaderText = Traducir("Acciones");
            }
            btnVolver.Text = Traducir("Volver");
            rfvPrecio.ErrorMessage = Traducir("El precio es obligatorio.");
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/GestionFinanciera.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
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
            catch (Exception ex)
            {
                MostrarError(Traducir("Se produjo un error al consultar los planes de suscripción.") + " " + TraducirError(ex.Message));
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarPlanes();
            pnlEditarPlan.Visible = false; // Ocultar panel si filtran
        }

        protected void gvPlanes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int planId = int.Parse(e.CommandArgument.ToString());

            try
            {
                if (e.CommandName == "Modificar")
                {
                    // Buscamos el plan en la BLL para cargar sus datos actuales en el panel inferior
                    PlanSuscripcionBE plan = planBLL.GetById(planId);
                    if (plan != null)
                    {
                        hfPlanIdEdicion.Value = plan.PlanSuscripcionId.ToString();
                        litTituloEdicionPlan.Text = Server.HtmlEncode(
                            Traducir("Modificar Precio del Plan:") + " " + Traducir(plan.Nombre ?? ""));
                        txtPrecioEdicion.Text = plan.PrecioMensual.ToString("0.00", CultureInfo.InvariantCulture);

                        pnlEditarPlan.Visible = true; // Mostramos el panel de edición
                        lblError.Visible = false;
                    }
                }
                else if (e.CommandName == "Desactivar")
                {
                    PlanSuscripcionBE plan = planBLL.GetById(planId);
                    if (EsPlanGratuito(plan))
                    {
                        MostrarError(Traducir("El plan gratuito no puede desactivarse."));
                        pnlEditarPlan.Visible = false;
                        return;
                    }

                    planBLL.Desactivar(planId);
                    MostrarExito(Traducir("El plan fue desactivado correctamente."));
                    pnlEditarPlan.Visible = false;
                    CargarPlanes();
                }
                else if (e.CommandName == "Activar")
                {
                    planBLL.Activar(planId); // Activo = 1 (método que cambia el estado a verdadero)
                    MostrarExito(Traducir("El plan fue activado correctamente."));
                    pnlEditarPlan.Visible = false;
                    CargarPlanes();
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        protected void btnGuardarEdicion_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int planId = int.Parse(hfPlanIdEdicion.Value);
                PlanSuscripcionBE plan = planBLL.GetById(planId);

                if (plan != null)
                {
                    // Parseo seguro del precio ingresado
                    if (decimal.TryParse(txtPrecioEdicion.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal nuevoPrecio))
                    {
                        plan.PrecioMensual = nuevoPrecio;

                        // Método en tu BLL que solo actualiza Precio y Activo (sin tocar beneficios)
                        planBLL.Update(plan);

                        MostrarExito(Traducir("El plan se actualizó correctamente."));
                        pnlEditarPlan.Visible = false;
                        CargarPlanes();
                    }
                    else
                    {
                        MostrarError(Traducir("Formato de precio inválido. Utilice números con punto decimal (ej: 1500.00)."));
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError(Traducir("Error al actualizar el plan:") + " " + TraducirError(ex.Message));
            }
        }

        private bool EsPlanGratuito(PlanSuscripcionBE plan)
        {
            if (plan == null) return false;
            return string.Equals(plan.Nombre?.Trim(), "Plan Basic", StringComparison.OrdinalIgnoreCase)
                   || plan.PrecioMensual == 0m;
        }

        protected void btnCancelarEdicion_Click(object sender, EventArgs e)
        {
            pnlEditarPlan.Visible = false;
            lblError.Visible = false;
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