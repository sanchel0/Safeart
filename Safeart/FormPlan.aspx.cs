using BE;
using BLL;
using Services;
using System;
using System.Globalization;

namespace Safeart
{
    public partial class FormPlan : BasePage
    {
        private PlanSuscripcionBLL planBLL = new PlanSuscripcionBLL();

        // Ajustar al nombre real de tu enum de patentes
        protected override Patente? PatenteRequerida => Patente.GestionPlanes;

        // Id del plan en edición (0 = alta)
        private int PlanIdActual
        {
            get { return ViewState["PlanId"] == null ? 0 : (int)ViewState["PlanId"]; }
            set { ViewState["PlanId"] = value; }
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

                string idQuery = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(idQuery) && int.TryParse(idQuery, out int id))
                {
                    // ==========================================
                    // MODO EDICIÓN / MODIFICACIÓN
                    // ==========================================
                    litTituloForm.Text = "Modificar Plan";
                    btnGuardar.Text = "Guardar Cambios";
                    CargarDatosPlan(id);
                }
                else
                {
                    // ==========================================
                    // MODO ALTA / NUEVO
                    // ==========================================
                    litTituloForm.Text = "Crear Nuevo Plan";
                    PlanIdActual = 0;
                }
            }
        }

        private void CargarDatosPlan(int id)
        {
            try
            {
                var plan = planBLL.GetById(id);

                if (plan == null)
                {
                    Response.Redirect("ListadoPlanes.aspx", false);
                    return;
                }

                PlanIdActual = plan.PlanSuscripcionId;
                txtNombre.Text = plan.Nombre;
                txtDescripcion.Text = plan.Descripcion;
                txtPrecio.Text = plan.PrecioMensual.ToString("0.00");
            }
            catch (Exception)
            {
                MostrarError("Se produjo un error al consultar el plan de suscripción.");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // ERR035: precio con formato inválido
                if (!decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal precio) || precio <= 0)
                {
                    MostrarError("El precio mensual debe ser un número mayor a cero.");
                    return;
                }

                var plan = new PlanSuscripcionBE
                {
                    PlanSuscripcionId = PlanIdActual,
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                    PrecioMensual = Math.Round(precio, 2)
                };

                // La BLL valida (nombre duplicado, longitudes), calcula DVH y registra en bitácora
                if (PlanIdActual == 0)
                {
                    planBLL.Insert(plan);
                    Session["MsgExito"] = "El plan fue creado correctamente.";
                }
                else
                {
                    planBLL.Update(plan);
                    Session["MsgExito"] = "El plan fue modificado correctamente.";
                }

                Response.Redirect("ListadoPlanes.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoPlanes.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }
    }
}
