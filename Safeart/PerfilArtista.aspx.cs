using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class PerfilArtista : BasePage
    {
        private ArtistaBLL artistaBLL = new ArtistaBLL();
        private ServicioBLL servicioBLL = new ServicioBLL();
        private ObraBLL obraBLL = new ObraBLL();

        // Patente del cliente (en RegisterCliente se crea "Catalogo"). Ajustar si tu enum se llama distinto.
        //protected override Patente? PatenteRequerida => Patente.Catalogo;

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

                // Se necesita un id válido: PerfilArtista.aspx?id=5
                if (!int.TryParse(Request.QueryString["id"], out int artistaId))
                {
                    Response.Redirect("BuscarArtistas.aspx", false);
                    return;
                }

                CargarPerfil(artistaId);
            }
        }

        private void CargarPerfil(int artistaId)
        {
            try
            {
                // Devuelve null si no existe o no es un artista visible
                UsuarioBE artista = artistaBLL.GetPerfilPublico(artistaId);

                if (artista == null)
                {
                    // ERR036
                    MostrarError("El usuario no posee permisos para acceder al perfil solicitado.");
                    return;
                }

                List<ServicioBE> servicios = servicioBLL.GetActivosByArtista(artistaId);
                List<ObraBE> obras = obraBLL.GetByArtista(artistaId)
                                            .OrderByDescending(o => o.FechaCreacion)
                                            .ToList();

                litUsername.Text = artista.Username;

                rptObras.DataSource = obras;
                rptObras.DataBind();
                pnlSinObras.Visible = obras.Count == 0;

                rptServicios.DataSource = servicios;
                rptServicios.DataBind();
                pnlSinServicios.Visible = servicios.Count == 0;

                pnlContenido.Visible = true;
            }
            catch (Exception)
            {
                // ERR029
                MostrarError("Se ha producido un error al consultar la información del artista y sus servicios.");
            }
        }

        protected void rptServicios_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Contratar") return;

            int servicioId = int.Parse(e.CommandArgument.ToString());

            try
            {
                // Verifica que el servicio siga activo antes de iniciar la contratación
                var servicio = servicioBLL.GetDetalle(servicioId);
                if (servicio == null)
                {
                    MostrarError("El servicio seleccionado ya no está disponible.");
                    return;
                }

                // Pantalla del caso de uso de contratación (pendiente de crear)
                Response.Redirect("SolicitarPedido.aspx?servicioId=" + servicioId, false);
            }
            catch (Exception)
            {
                MostrarError("Se ha producido un error al consultar la información del artista y sus servicios.");
            }
        }

        // ===== Helpers de formato para el aspx =====

        protected string Resumir(object texto, int max)
        {
            string t = texto == null ? "" : texto.ToString();
            return t.Length <= max ? t : t.Substring(0, max) + "...";
        }

        protected string Dias(object dias)
        {
            return dias == null || dias == DBNull.Value
                ? Traducir("Plazo a convenir")
                : dias + (Convert.ToInt32(dias) == 1 ? Traducir(" día") : Traducir(" días"));
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(TraducirError(mensaje));
            lblError.Visible = true;
        }
    }
}
