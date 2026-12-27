using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class CtrlComision : System.Web.UI.UserControl
    {
        private LanguageObserver languageObserver;
        private ComisionBLL comisionBLL = new ComisionBLL();

        /// <summary>Se dispara luego de actualizar la comisión con éxito.</summary>
        public event EventHandler ComisionActualizada;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            CargarComision();
        }

        private void CargarComision()
        {
            try
            {
                ComisionBE comisionActiva = comisionBLL.GetComisionActiva();

                litComisionActual.Text = comisionActiva != null
                    ? comisionActiva.Porcentaje.ToString("N2", CultureInfo.InvariantCulture)
                    : Traducir("0.00 (Sin configurar)");
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        protected void btnActualizarComision_Click(object sender, EventArgs e)
        {
            OcultarMensajes();
            try
            {
                if (!decimal.TryParse(txtNuevoPorcentaje.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal nuevoPorcentaje))
                {
                    throw new Exception("Porcentaje inválido. Ingrese un valor numérico.");
                }

                comisionBLL.ActualizarComision(nuevoPorcentaje);

                txtNuevoPorcentaje.Text = string.Empty;
                CargarComision();
                MostrarExito(Traducir("Comisión global actualizada exitosamente."));
                ComisionActualizada?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MostrarError(TraducirError(ex.Message));
            }
        }

        private void MostrarError(string mensaje)
        {
            OcultarMensajes();
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarExito(string mensaje)
        {
            OcultarMensajes();
            lblExito.Text = Server.HtmlEncode(mensaje);
            lblExito.Visible = true;
        }

        private void OcultarMensajes()
        {
            lblError.Visible = false;
            lblExito.Visible = false;
        }

        protected string Traducir(string key)
        {
            return TranslationService.Translate(key);
        }

        protected string TraducirError(string exceptionMessage)
        {
            string traduccion = Traducir(exceptionMessage);

            if (traduccion == exceptionMessage)
            {
                string errorGenerico = Traducir("unexpectedError");
                return errorGenerico == "unexpectedError"
                    ? "Ocurrió un error inesperado en el sistema."
                    : errorGenerico;
            }

            return traduccion;
        }
    }
}