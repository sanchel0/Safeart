using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;

namespace Safeart
{
    public partial class BuscarArtistas : BasePage
    {
        private ArtistaBLL artistaBLL = new ArtistaBLL();

        // Patente del cliente (en RegisterCliente se crea "Catalogo"). Ajustar si tu enum se llama distinto.
        //protected override Patente? PatenteRequerida => Patente.Catalogo;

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
                // Por defecto se listan todos los artistas visibles
                Buscar();
            }
        }

        private void Buscar()
        {
            try
            {
                List<UsuarioBE> artistas = artistaBLL.Buscar(txtBuscar.Text.Trim());

                rptArtistas.DataSource = artistas;
                rptArtistas.DataBind();

                // ERR010: sin resultados
                pnlVacio.Visible = artistas.Count == 0;
                lblError.Visible = false;
            }
            catch (Exception)
            {
                // ERR029
                lblError.Text = "Se ha producido un error al consultar la información de los artistas.";
                lblError.Visible = true;
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            Buscar();
        }
    }
}
