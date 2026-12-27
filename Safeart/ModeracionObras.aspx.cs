using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class ModeracionObras : BasePage
    {
        private ObraBLL obraBLL = new ObraBLL();

        protected override Patente? PatenteRequerida => Patente.ModeracionObras;

        public static readonly string[] Motivos =
            { "Copyright / Reclamo legal", "Contenido para adultos / Inadecuado", "Otro" };

        private static readonly string[] ExtensionesImagen = { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp" };

        // Obra que se está por dar de baja (sobrevive entre postbacks)
        private int ObraEnBajaId
        {
            get { return ViewState["ObraEnBajaId"] != null ? (int)ViewState["ObraEnBajaId"] : 0; }
            set { ViewState["ObraEnBajaId"] = value; }
        }

        // Lo usa el .aspx para decidir si muestra <img> o solo el nombre del archivo
        protected bool EsImagen(string url)
        {
            string ext = System.IO.Path.GetExtension(url ?? "").ToLowerInvariant();
            return ExtensionesImagen.Contains(ext);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlFiltroEstado.Items.Add(new ListItem(Traducir("Activas"), "A"));
                ddlFiltroEstado.Items.Add(new ListItem(Traducir("Dadas de baja"), "B"));
                ddlFiltroEstado.Items.Add(new ListItem(Traducir("Todas"), ""));

                foreach (var m in Motivos)
                    ddlMotivo.Items.Add(new ListItem(Traducir(m), m));

                CargarObras();
            }
        }

        private void CargarObras()
        {
            try
            {
                List<ObraBE> obras = obraBLL.GetAllParaModeracion(); // solo activas

                string titulo = txtFiltroTitulo.Text.Trim();
                if (titulo.Length > 0)
                    obras = obras.Where(o => o.Titulo.IndexOf(titulo, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

                string artista = txtFiltroArtista.Text.Trim();
                if (artista.Length > 0)
                    obras = obras.Where(o => (o.NombreArtista ?? "").IndexOf(artista, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

                if (ddlFiltroEstado.SelectedValue == "A")
                    obras = obras.Where(o => o.Activo).ToList();
                else if (ddlFiltroEstado.SelectedValue == "B")
                    obras = obras.Where(o => !o.Activo).ToList();

                rptObras.DataSource = obras;
                rptObras.DataBind();

                lblVacio.Visible = obras.Count == 0;
                if (obras.Count == 0)
                    lblVacio.Text = Traducir("No se encontraron obras que coincidan con los criterios ingresados.");
            }
            catch (Exception ex)
            {
                MostrarError(Traducir("Error al consultar las obras:") + " " + TraducirError(ex.Message));
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarObras();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltroTitulo.Text = string.Empty;
            txtFiltroArtista.Text = string.Empty;
            ddlFiltroEstado.SelectedIndex = 0;
            CargarObras();
        }

        protected void rptObras_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Baja" && e.CommandName != "Reactivar") return;

            int obraId = int.Parse(e.CommandArgument.ToString());

            try
            {
                if (e.CommandName == "Baja")
                {
                    var obra = obraBLL.GetById(obraId);
                    if (obra == null || !obra.Activo)
                    {
                        MostrarError(Traducir("La obra seleccionada no existe o ya está dada de baja."));
                        CargarObras();
                        return;
                    }

                    ObraEnBajaId = obraId;
                    litTituloBaja.Text = Server.HtmlEncode(Traducir("Dar de baja la obra:") + " " + obra.Titulo);
                    ddlMotivo.SelectedIndex = 0;
                    txtObservacion.Text = string.Empty;
                    pnlBaja.Visible = true;

                    ScriptManager_ScrollAPanel();
                }
                else
                {
                    obraBLL.ReactivarPorModeracion(obraId);
                    MostrarExito(Traducir("La obra fue reactivada correctamente."));
                    CargarObras();
                }
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        private void ScriptManager_ScrollAPanel()
        {
            ClientScript.RegisterStartupScript(GetType(), "scrollPanel",
                "document.getElementById('" + pnlBaja.ClientID + "').scrollIntoView({behavior:'smooth'});", true);
        }

        protected void btnConfirmarBaja_Click(object sender, EventArgs e)
        {
            if (ObraEnBajaId == 0) return;

            try
            {
                bool correoEnviado = obraBLL.DarDeBajaPorModeracion(
                    ObraEnBajaId, ddlMotivo.SelectedValue, txtObservacion.Text.Trim());

                pnlBaja.Visible = false;
                ObraEnBajaId = 0;
                CargarObras();

                if (correoEnviado)
                    MostrarExito(Traducir("La obra fue dada de baja y se notificó al artista por correo."));
                else
                    MostrarExito(Traducir("La obra fue dada de baja, pero no se pudo enviar el correo al artista."));
            }
            catch (Exception ex)
            {
                MostrarError(Traducir("Error al dar de baja la obra:") + " " + TraducirError(ex.Message));
            }
        }

        protected void btnCancelarBaja_Click(object sender, EventArgs e)
        {
            pnlBaja.Visible = false;
            ObraEnBajaId = 0;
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