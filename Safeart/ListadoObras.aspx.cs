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
    public partial class ListadoObras : BasePage
    {
        private ObraBLL obraBLL = new ObraBLL();

        // Ajustar al nombre real de tu enum de patentes
        protected override Patente? PatenteRequerida => Patente.GestionObras;
        protected string ScriptConfirmarEliminar
        {
            get
            {
                string msg = Traducir("¿Confirma la eliminación de esta obra?")
                                .Replace("\\", "\\\\").Replace("'", "\\'");
                return "return saConfirmar(this, '" + msg + "');";
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ctrlConfirmar.Titulo = Traducir("Confirmar acción");
            ctrlConfirmar.TextoAceptar = Traducir("Aceptar");
            ctrlConfirmar.TextoCancelar = Traducir("Cancelar");
            if (!IsPostBack)
            {
                // Mensaje de éxito que viene del formulario (carga/modificación)
                if (Session["MsgExito"] != null)
                {
                    MostrarExito(Session["MsgExito"].ToString());
                    Session.Remove("MsgExito");
                }

                CargarObras();
            }
        }

        private int ObtenerArtistaId()
        {
            return SessionManager.User.ID;
        }

        private void CargarObras()
        {
            try
            {
                //
                List<ObraBE> obras = obraBLL.GetByArtistaTodas(ObtenerArtistaId())
                                            .OrderByDescending(o => o.FechaCreacion)
                                            .ToList();

                if (ddlEstado.SelectedValue == "1")
                    obras = obras.Where(o => o.Activo).ToList();
                else if (ddlEstado.SelectedValue == "0")
                    obras = obras.Where(o => !o.Activo).ToList();

                string texto = txtBuscar.Text.Trim();
                if (!string.IsNullOrEmpty(texto))
                {
                    obras = obras.Where(o =>
                        (o.Titulo ?? "").IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (o.Descripcion ?? "").IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                // TextMode="Date" envía yyyy-MM-dd
                if (DateTime.TryParseExact(txtDesde.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime desde))
                    obras = obras.Where(o => o.FechaCreacion >= desde).ToList();

                if (DateTime.TryParseExact(txtHasta.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime hasta))
                    obras = obras.Where(o => o.FechaCreacion < hasta.AddDays(1)).ToList();

                rptObras.DataSource = obras;
                rptObras.DataBind();

                pnlVacio.Visible = obras.Count == 0;
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        // Descripción corta para la tarjeta
        protected string Resumir(object descripcion)
        {
            string d = descripcion == null ? "" : descripcion.ToString();
            return d.Length <= 80 ? d : d.Substring(0, 80) + "...";
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarObras();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            txtDesde.Text = string.Empty;
            txtHasta.Text = string.Empty;
            ddlEstado.SelectedIndex = 0;
            CargarObras();
        }

        protected string EstadoTexto(bool activo, bool bajaPorModeracion)
        {
            if (activo) return Traducir("Activa");
            return Traducir(bajaPorModeracion ? "Dada de baja por moderación" : "Inactiva");
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            // Sin parámetros: modo Carga
            Response.Redirect("FormObra.aspx", false);
        }

        protected void rptObras_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Modificar" && e.CommandName != "Eliminar" && e.CommandName != "Reactivar") return;

            int obraId = int.Parse(e.CommandArgument.ToString());

            try
            {
                var obra = obraBLL.GetById(obraId);
                if (obra == null || obra.ArtistaId != ObtenerArtistaId())
                {
                    MostrarError(Traducir("La obra seleccionada no existe o no le pertenece."));
                    return;
                }

                if (e.CommandName == "Reactivar")
                {
                    obraBLL.ReactivarPropia(obraId); // valida que no sea baja por moderación
                    MostrarExito(Traducir("La obra fue reactivada correctamente."));
                    CargarObras();
                    return;
                }

                // Modificar y Eliminar solo sobre obras activas
                if (!obra.Activo)
                {
                    MostrarError(Traducir("La obra seleccionada no existe o no le pertenece."));
                    return;
                }

                if (e.CommandName == "Modificar")
                {
                    Response.Redirect($"FormObra.aspx?id={obraId}", false);
                }
                else
                {
                    obraBLL.Delete(obraId);
                    MostrarExito(Traducir("La obra fue eliminada correctamente."));
                    CargarObras();
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        private void MostrarError(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = mensaje;
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            lblError.Visible = false;
            lblExito.Text = mensaje;
            lblExito.Visible = true;
        }
        protected void rptObras_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            foreach (string id in new[] { "btnEditar", "btnEliminar", "btnReactivar" })
            {
                var btn = e.Item.FindControl(id) as Button;
                if (btn != null) btn.Text = Traducir(btn.Text);
            }
        }
    }
}