using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Respaldos : BasePage
    {
        private BackupRestoreBLL backupRestoreBLL = new BackupRestoreBLL();

        // Es preferible usar Server.MapPath o rutas configuradas, pero mantenemos tu estructura base
        private string backupPath = "C:\\Backup\\Safeart\\";
        protected override Patente? PatenteRequerida => Patente.Respaldos;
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
            }
        }

        protected void btnAplicarB_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(backupPath))
                {
                    // Asegurar que el directorio físico exista en el servidor/equipo local
                    if (!Directory.Exists(backupPath))
                    {
                        Directory.CreateDirectory(backupPath);
                    }

                    backupRestoreBLL.Backup(backupPath);
                    MostrarMensaje(Traducir("Backup exitoso."), false);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(TraducirError(ex.Message), true);
                EventoBLL.Insert(Operacion.Error);
            }
        }

        protected void btnAplicarR_Click(object sender, EventArgs e)
        {
            try
            {
                string restorePath = string.Empty;

                if (fileRestore.HasFile)
                {
                    string extension = Path.GetExtension(fileRestore.FileName);
                    if (!extension.Equals(".bak", StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarMensaje(Traducir("El archivo debe tener extensión .bak"), true);
                        return;
                    }

                    // Asegurar que el directorio de respaldo exista
                    if (!Directory.Exists(backupPath))
                    {
                        Directory.CreateDirectory(backupPath);
                    }

                    string savePath = Path.Combine(backupPath, Path.GetFileName(fileRestore.FileName));
                    fileRestore.SaveAs(savePath);
                    restorePath = savePath;
                }

                if (!string.IsNullOrEmpty(restorePath))
                {
                    backupRestoreBLL.Restore(restorePath);
                    MostrarMensaje(Traducir("Restore exitoso."), false);
                }
                else
                {
                    MostrarMensaje(Traducir("Debe seleccionar un archivo válido."), true);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(TraducirError(ex.Message), true);
                EventoBLL.Insert(Operacion.Error);
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx", false);
        }

        private void MostrarMensaje(string mensaje, bool esError)
        {
            if (string.IsNullOrEmpty(mensaje))
            {
                lblMessage.Visible = false;
                lblMessage.Text = "";
                return;
            }

            lblMessage.Text = mensaje;
            lblMessage.Visible = true;
            lblMessage.CssClass = esError ? "sa-alert-error" : "sa-alert-success";
        }
    }
}