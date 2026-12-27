using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Reparacion : BasePage
    {
        // Fila que se muestra en la grilla
        public class FilaInconsistencia
        {
            public string Tabla { get; set; }
            public string TipoClave { get; set; }   // Add / Update / Delete / Missing (para el estilo)
            public string Tipo { get; set; }
            public string Detalle { get; set; }
        }

        private const string TablaControl = "DigitosVerificadores";

        DigitoVerificadorBLL dv;
        string username = string.Empty;
        protected override Patente? PatenteRequerida => Patente.Reparacion;

        // ---------------------------------------------------------------
        // Helpers de sesión
        // ---------------------------------------------------------------
        private Dictionary<string, Dictionary<string, List<string>>> ObtenerInconsistencias()
        {
            return Session["Inconsistencias"] as Dictionary<string, Dictionary<string, List<string>>>;
        }

        private bool BdEliminada()
        {
            return Session["BdEliminada"] != null && Convert.ToBoolean(Session["BdEliminada"]);
        }

        private bool HayTablaFaltante()
        {
            var inc = ObtenerInconsistencias();
            return inc != null && inc.Values.Any(t => t.ContainsKey("Missing"));
        }

        private void MostrarMensaje(string texto, bool esError)
        {
            lblMessage.Text = texto;
            lblMessage.CssClass = esError ? "sa-alert-error" : "sa-alert-success";
            lblMessage.Visible = true;
        }

        // ---------------------------------------------------------------
        // Page_Load
        // ---------------------------------------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            dv = new DigitoVerificadorBLL();

            // 1. ¿Viene del flujo de contingencia?
            // (login y patente ya los validó BasePage en OnInit)
            if (Session["EmergencyUsername"] == null || Session["Inconsistencias"] == null)
            {
                Response.Redirect("Login.aspx", true);
                return;
            }

            // 2. ¿La base SIGUE teniendo problemas?
            dv = new DigitoVerificadorBLL();
            bool hayProblemas = dv.HayInconsistencias();

            if (!hayProblemas && !dv.BaseDatosEliminada)
            {
                LimpiarSesionContingencia();
                Response.Redirect("Login.aspx", true);
                return;
            }

            if (Session["EmergencyUsername"] != null && Session["Inconsistencias"] != null)
            {
                username = Session["EmergencyUsername"].ToString();

                TraducirControles();

                pnlRecalcular.Visible = !BdEliminada() && !HayTablaFaltante();

                if (!IsPostBack)
                {
                    MostrarAvisos();
                    RecargarGrilla();
                }
            }
            else
            {
                // Si intenta entrar directo sin pasar por el flujo de contingencia
                Response.Redirect("AccessDenied.aspx", true);
            }
        }

        private void TraducirControles()
        {
            hTitulo.InnerText = Traducir("Reparación y Restauración");
            hDetalle.InnerText = Traducir("Inconsistencias detectadas");
            lblIntegridad.Text = Traducir("Integridad de Datos");
            btnRecalcular.Text = Traducir("Recalcular DV");
            lblRestore.Text = Traducir("Restaurar Base de Datos (Restore)");
            btnRestore.Text = Traducir("Ejecutar Restore");
            btnSalir.Text = Traducir("Volver");
        }

        // ---------------------------------------------------------------
        // Avisos de texto (BD eliminada / tabla de control)
        // ---------------------------------------------------------------
        private void MostrarAvisos()
        {
            if (BdEliminada())
            {
                lblAvisoBD.Text = Traducir("Se detectó que la base de datos fue eliminada o no existe.");
                lblAvisoBD.Visible = true;
            }

            var inconsistencias = ObtenerInconsistencias();
            if (inconsistencias != null && inconsistencias.ContainsKey(TablaControl))
            {
                lblAvisoControl.Text = Traducir(
                    "Se detectó una alteración en la tabla de dígitos verificadores.");
                lblAvisoControl.Visible = true;
            }
        }

        // ---------------------------------------------------------------
        // Grilla
        // ---------------------------------------------------------------
        private List<FilaInconsistencia> ConstruirFilas()
        {
            var filas = new List<FilaInconsistencia>();
            var inconsistencias = ObtenerInconsistencias();

            if (inconsistencias == null)
                return filas;

            // La tabla de control no va en la grilla: se informa con un aviso genérico
            foreach (var tabla in inconsistencias.Where(t => t.Key != TablaControl))
            {
                string nombreTabla = Traducir(tabla.Key);

                foreach (var cambio in tabla.Value)
                {
                    switch (cambio.Key)
                    {
                        case "Add":
                            foreach (var id in cambio.Value)
                                filas.Add(new FilaInconsistencia
                                {
                                    Tabla = nombreTabla,
                                    TipoClave = "Add",
                                    Tipo = Traducir("Registro agregado"),
                                    Detalle = Traducir("ID") + " " + id
                                });
                            break;

                        case "Update":
                            foreach (var id in cambio.Value)
                                filas.Add(new FilaInconsistencia
                                {
                                    Tabla = nombreTabla,
                                    TipoClave = "Update",
                                    Tipo = Traducir("Registro modificado"),
                                    Detalle = Traducir("ID") + " " + id
                                });
                            break;

                        case "Delete":
                            foreach (var id in cambio.Value)
                                filas.Add(new FilaInconsistencia
                                {
                                    Tabla = nombreTabla,
                                    TipoClave = "Delete",
                                    Tipo = Traducir("Registro eliminado"),
                                    Detalle = Traducir("ID") + " " + id
                                });
                            break;

                        case "Missing":
                            filas.Add(new FilaInconsistencia
                            {
                                Tabla = nombreTabla,
                                TipoClave = "Missing",
                                Tipo = Traducir("Tabla inexistente"),
                                Detalle = Traducir("La tabla no existe en la base de datos")
                            });
                            break;
                    }
                }
            }

            return filas;
        }

        private void RecargarGrilla()
        {
            var filas = ConstruirFilas();

            // Solo se muestra la tabla si hay inconsistencias en tablas de negocio
            pnlDetalle.Visible = filas.Any();
            if (!filas.Any())
                return;

            gvInconsistencias.Columns[0].HeaderText = Traducir("Tabla");
            gvInconsistencias.Columns[1].HeaderText = Traducir("Tipo de inconsistencia");
            gvInconsistencias.Columns[2].HeaderText = Traducir("Detalle");

            lblResumen.Text = Traducir("Total de inconsistencias:") + " " + filas.Count;

            gvInconsistencias.DataSource = filas;
            gvInconsistencias.DataBind();
        }

        protected void gvInconsistencias_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvInconsistencias.PageIndex = e.NewPageIndex;
            RecargarGrilla();
        }

        protected void gvInconsistencias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            var fila = e.Row.DataItem as FilaInconsistencia;
            if (fila == null)
                return;

            e.Row.Cells[1].CssClass = "sa-tipo-" + fila.TipoClave.ToLowerInvariant();
        }

        // ---------------------------------------------------------------
        // Acciones
        // ---------------------------------------------------------------
        protected void btnRecalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (BdEliminada())
                {
                    MostrarMensaje(Traducir("La base de datos no existe. Debe restaurarla desde un backup."), true);
                    return;
                }

                if (HayTablaFaltante())
                {
                    MostrarMensaje(Traducir("Faltan tablas en la base de datos. Debe restaurarla desde un backup."), true);
                    return;
                }

                // 1. Recalcular los dígitos verificadores
                dv.RecalculateAllDVs();

                // 2. Registrar BD eliminada (si aplica), tablas inconsistentes y RecalcularDVs
                RegistrarEventosContingencia(Operacion.RecalcularDVs);

                // 3. Destruir la sesión de contingencia
                LimpiarSesionContingencia();

                // 4. Redirigir al Login para que el usuario real ingrese normalmente
                Response.Redirect("Login.aspx", false);
            }
            catch (Exception ex)
            {
                MostrarMensaje(Traducir("Error al recalcular dígitos verificadores: ") + TraducirError(ex.Message), true);
            }
        }

        protected void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                string savePath = string.Empty;

                if (fileRestore.HasFile)
                {
                    string extension = Path.GetExtension(fileRestore.FileName);
                    if (!extension.Equals(".bak", StringComparison.OrdinalIgnoreCase))
                    {
                        MostrarMensaje(Traducir("El archivo debe tener extensión .bak"), true);
                        return;
                    }

                    string folder = @"C:\Backup\SafeArt\";
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    savePath = Path.Combine(folder, Path.GetFileName(fileRestore.FileName));
                    fileRestore.SaveAs(savePath);
                }

                if (!string.IsNullOrEmpty(savePath))
                {
                    // 1. Ejecutar la restauración
                    new BackupRestoreBLL().RestoreReparacion(savePath);

                    // 2. Registrar BD eliminada (si aplica), tablas inconsistentes y Restore
                    RegistrarEventosContingencia(Operacion.Restore);

                    // 3. Destruir la sesión de contingencia
                    LimpiarSesionContingencia();

                    // 4. Redirigir al Login para iniciar sesión
                    Response.Redirect("Login.aspx", false);
                }
                else
                {
                    MostrarMensaje(TraducirError("Debe seleccionar un archivo."), true);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(TraducirError(ex.Message), true);
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session.Remove("Inconsistencias");
            Session.Remove("EmergencyUsername");
            Session.Remove("BdEliminada");
            SessionManager.Logout();
            Response.Redirect("Login.aspx", false);
        }

        private void LimpiarSesionContingencia()
        {
            Session.Remove("Inconsistencias");
            Session.Remove("EmergencyUsername");
            Session.Remove("BdEliminada");
            SessionManager.Logout();
        }

        // ---------------------------------------------------------------
        // Bitácora
        // ---------------------------------------------------------------
        private void RegistrarEventosContingencia(Operacion operacionReparacion)
        {
            if (string.IsNullOrEmpty(username) && Session["EmergencyUsername"] != null)
                username = Session["EmergencyUsername"].ToString();

            if (BdEliminada())
                RegistrarSeguro(Operacion.BaseDatosEliminada, null);

            var inconsistencias = ObtenerInconsistencias();
            if (inconsistencias != null)
            {
                foreach (var tabla in inconsistencias)
                    foreach (var cambio in tabla.Value)
                        foreach (var valor in cambio.Value)
                        {
                            string detalle;
                            switch (cambio.Key)
                            {
                                case "Add": detalle = "Se agregó el registro ID " + valor; break;
                                case "Update": detalle = "Se modificó el registro ID " + valor; break;
                                case "Delete": detalle = "Se eliminó el registro ID " + valor; break;
                                case "Missing": detalle = "La tabla no existe"; break;
                                default: detalle = "Control alterado para la tabla " + valor; break;
                            }

                            if (!Enum.TryParse("Inconsistencia" + tabla.Key, out Operacion op))
                                op = Operacion.Error;

                            RegistrarSeguro(op, detalle);
                        }
            }

            EventoBLL.Insert(operacionReparacion, username);
        }

        // Si el usuario ya no existe en la BD, el insert falla; eso no debe trabar la reparación
        private void RegistrarSeguro(Operacion op, string detalle)
        {
            try { EventoBLL.Insert(op, username, detalle); }
            catch (Exception) { }
        }

        /*private void RegistrarEventosContingencia(Operacion operacionReparacion)
        {
            if (string.IsNullOrEmpty(username) && Session["EmergencyUsername"] != null)
                username = Session["EmergencyUsername"].ToString();

            if (BdEliminada())
            {
                EventoBLL.Insert(Operacion.BaseDatosEliminada, username);
            }

            var inconsistencias = ObtenerInconsistencias();
            if (inconsistencias != null && inconsistencias.Any())
            {
                foreach (var tabla in inconsistencias)
                {
                    if (TryObtenerOperacionInconsistencia(tabla.Key, out Operacion opTabla))
                    {
                        EventoBLL.Insert(opTabla, username);
                    }
                }
            }

            EventoBLL.Insert(operacionReparacion, username);
        }*/

        /*private bool TryObtenerOperacionInconsistencia(string nombreTabla, out Operacion operacion)
        {
            operacion = Operacion.None;
            if (string.IsNullOrWhiteSpace(nombreTabla))
                return false;

            string clave = nombreTabla.Trim().ToLowerInvariant();

            switch (clave)
            {
                case "usuario":
                case "usuarios":
                    operacion = Operacion.InconsistenciaUsuario;
                    return true;

                case "permiso":
                case "permisos":
                    operacion = Operacion.InconsistenciaPermisos;
                    return true;

                case "permisospermiso":
                case "permisospermisos":
                    operacion = Operacion.InconsistenciaPermisosPermisos;
                    return true;

                case "evento":
                case "eventos":
                    operacion = Operacion.InconsistenciaEventos;
                    return true;

                case "historialbitacora":
                case "historialbitacoras":
                    operacion = Operacion.InconsistenciaHistorialBitacora;
                    return true;

                case "suscripcion":
                case "suscripciones":
                    operacion = Operacion.InconsistenciaSuscripcion;
                    return true;

                case "disputa":
                case "disputas":
                    operacion = Operacion.InconsistenciaDisputa;
                    return true;

                case "plansuscripcion":
                case "plansuscripciones":
                    operacion = Operacion.InconsistenciaPlanSuscripcion;
                    return true;

                case "escrow":
                case "escrows":
                    operacion = Operacion.InconsistenciaEscrow;
                    return true;

                case "transaccion":
                case "transacciones":
                    operacion = Operacion.InconsistenciaTransaccion;
                    return true;

                case "pedido":
                case "pedidos":
                    operacion = Operacion.InconsistenciaPedido;
                    return true;

                case "comision":
                case "comisiones":
                    operacion = Operacion.InconsistenciaComision;
                    return true;

                case "pago":
                case "pagos":
                    operacion = Operacion.InconsistenciaPago;
                    return true;

                case "obra":
                case "obras":
                    operacion = Operacion.InconsistenciaObra;
                    return true;

                case "intercambioarchivo":
                case "intercambioarchivos":
                    operacion = Operacion.InconsistenciaIntercambioArchivo;
                    return true;

                case "servicio":
                case "servicios":
                    operacion = Operacion.InconsistenciaServicio;
                    return true;

                case "archivo":
                case "archivos":
                    operacion = Operacion.InconsistenciaArchivo;
                    return true;

                case "digitosverificadores":
                    operacion = Operacion.InconsistenciaDigitosVerificadores;
                    return true;

                case "datosfiscales":
                    operacion = Operacion.InconsistenciaDatosFiscales;
                    return true;

                case "factura":
                case "facturas":
                    operacion = Operacion.InconsistenciaFactura;
                    return true;

                default:
                    return false;
            }
        }*/
    }
}