using BE;
using BLL;
using Services;
using System;
using System.IO;
using System.Linq;

namespace Safeart
{
    public partial class FormObra : BasePage
    {
        private ObraBLL obraBLL = new ObraBLL();

        // Ajustar al nombre real de tu enum de patentes

        private const int MaxBytes = 5 * 1024 * 1024; // 5 MB
        private const string CarpetaUploads = "~/Uploads/Portafolio/";
        protected override Patente? PatenteRequerida => Patente.GestionObras;
        // Id de la obra en edición (0 = carga nueva)
        private int ObraIdActual
        {
            get { return ViewState["ObraId"] == null ? 0 : (int)ViewState["ObraId"]; }
            set { ViewState["ObraId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string idQuery = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(idQuery) && int.TryParse(idQuery, out int id))
                {
                    // ==========================================
                    // MODO EDICIÓN / MODIFICACIÓN (solo datos textuales)
                    // ==========================================
                    litTituloForm.Text = Traducir("Modificar Obra");
                    btnGuardar.Text = Traducir("Guardar Cambios");
                    pnlArchivo.Visible = false;
                    CargarDatosObra(id);
                }
                else
                {
                    // ==========================================
                    // MODO CARGA / NUEVO
                    // ==========================================
                    litTituloForm.Text = Traducir("Cargar Nueva Obra");
                    ObraIdActual = 0;
                }
            }
        }

        private int ObtenerArtistaId()
        {
            return SessionManager.User.ID;
        }

        private void CargarDatosObra(int id)
        {
            var obra = obraBLL.GetById(id);

            // Debe existir y pertenecer al artista logueado
            if (obra == null || !obra.Activo || obra.ArtistaId != ObtenerArtistaId())
            {
                Response.Redirect("ListadoObras.aspx", false);
                return;
            }

            ObraIdActual = obra.ObraId;
            txtTitulo.Text = obra.Titulo;
            txtDescripcion.Text = obra.Descripcion;

            imgPreview.ImageUrl = ResolveUrl(obra.UrlArchivo);
            pnlPreview.Visible = true;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string rutaGuardada = null; // para limpiar si falla la BD

            try
            {
                if (txtDescripcion.Text.Trim().Length > 500)
                {
                    MostrarError(Traducir("La descripción no puede superar los 500 caracteres.")); 
                    return;
                }

                var obra = new ObraBE
                {
                    ObraId = ObraIdActual,
                    ArtistaId = ObtenerArtistaId(),
                    Titulo = txtTitulo.Text.Trim(),
                    Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim()
                };

                if (ObraIdActual == 0)
                {
                    // ---------- CARGA ----------
                    if (!ValidarArchivo(out string extension, out string tipoMime, out string error))
                    {
                        MostrarError(TraducirError(error));
                        return;
                    }

                    // Nombre físico = GUID (nunca el nombre que manda el cliente)
                    string nombreFisico = Guid.NewGuid().ToString("N") + extension;
                    string carpetaFisica = Server.MapPath(CarpetaUploads);
                    Directory.CreateDirectory(carpetaFisica);
                    rutaGuardada = Path.Combine(carpetaFisica, nombreFisico);
                    fuArchivo.SaveAs(rutaGuardada);

                    obra.NombreArchivo = nombreFisico;
                    obra.UrlArchivo = CarpetaUploads + nombreFisico;
                    obra.TipoArchivo = tipoMime;

                    obraBLL.Insert(obra);
                    Session["MsgExito"] = Traducir("La obra fue cargada correctamente.");
                }
                else
                {
                    // ---------- MODIFICACIÓN ----------
                    obraBLL.Update(obra);
                    Session["MsgExito"] = Traducir("La obra fue modificada correctamente.");
                }

                Response.Redirect("ListadoObras.aspx", false);
            }
            catch (Exception ex)
            {
                // Si el archivo ya se había guardado pero falló la BD, no dejar huérfanos
                if (rutaGuardada != null && File.Exists(rutaGuardada))
                {
                    try { File.Delete(rutaGuardada); } catch { }
                }

                MostrarError(TraducirError(ex.Message));
            }
        }

        // Valida presencia, extensión, tamaño y contenido real (firma) del archivo
        private bool ValidarArchivo(out string extension, out string tipoMime, out string error)
        {
            extension = null;
            tipoMime = null;
            error = null;

            // ERR041: campo obligatorio vacío
            if (!fuArchivo.HasFile)
            {
                error = "Debe seleccionar un archivo.";
                return false;
            }

            // ERR019: tamaño
            if (fuArchivo.PostedFile.ContentLength > MaxBytes)
            {
                error = "El archivo supera el tamaño máximo permitido (5 MB).";
                return false;
            }

            // ERR017: formato
            extension = Path.GetExtension(fuArchivo.FileName).ToLowerInvariant();
            string[] permitidas = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (!permitidas.Contains(extension))
            {
                error = "El formato del archivo no es compatible. Use JPG, PNG, GIF o WEBP.";
                return false;
            }

            // ERR018: el contenido real debe coincidir con una imagen válida
            tipoMime = DetectarTipoPorFirma();
            if (tipoMime == null)
            {
                error = "El archivo está dañado o su contenido no es una imagen válida.";
                return false;
            }

            return true;
        }

        // Lee los primeros bytes y devuelve el MIME real, o null si no es una imagen soportada
        private string DetectarTipoPorFirma()
        {
            var stream = fuArchivo.PostedFile.InputStream;
            byte[] h = new byte[12];
            stream.Position = 0;
            int n = stream.Read(h, 0, h.Length);
            stream.Position = 0;

            if (n < 12) return null;

            if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF)
                return "image/jpeg";

            if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47)
                return "image/png";

            if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38)
                return "image/gif";

            // WEBP: "RIFF"....."WEBP"
            if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46 &&
                h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50)
                return "image/webp";

            return null;
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListadoObras.aspx", false);
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
        }
    }
}
