using BE;
using BLL;
using Safeart;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UI
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        private LanguageObserver languageObserver;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Esto evita que el navegador guarde la página en caché y obligue a revalidar con el servidor al usar "Atrás"
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.MinValue);

            languageObserver = new LanguageObserver(this.Page);
            LanguageManager.Instance.RegisterObserver(languageObserver);
            LanguageManager.Instance.ChangeLanguage(SessionManager.Language);
            if (!IsPostBack)
            {
                MarcarMenuActivo();
                CargarDatosUsuario();
                if (SessionManager.User == null)
                {
                    // No logueado: mostrar Login y Menu, ocultar Logout y el resto
                    aMenu.Visible = true;
                    aServicios.Visible = true;
                    aArtistas.Visible = true;
                    aRegistro.Visible = true;
                    aLogin.Visible = true;

                    // Ocultar accesos operativos y de gestión
                    aPerfil.Visible = false;
                    ctrlLogout.Visible = false; 
                    //aLogout.Visible = false;
                    aMisPedidos.Visible = false;
                    aFinanzas.Visible = false;
                    aListadoUsuarios.Visible = false;
                    aListadoPerfiles.Visible = false;
                    aListadoServicios.Visible = false;
                    aListadoObras.Visible = false;
                    aModeracionObras.Visible = false;
                    aGestionFinanciera.Visible = false;
                    aListadoDisputas.Visible = false;
                    aRespaldos.Visible = false;
                    aAuditoriaEventos.Visible = false;
                }
                else
                {
                    // Logueado: mostrar Logout, ocultar Login, y mostrar dependiendo de las patentes
                    aLogin.Visible = false;
                    aRegistro.Visible = false;
                    aPerfil.Visible = true;
                    //aLogout.Visible = true;
                    ctrlLogout.Visible = true;
                    aMenu.Visible = true;

                    // Accesos Generales / Clientes y Artistas (según patentes)
                    /*aServicios.Visible = SessionManager.HasPatente(Patente.Catalogo);
                    aArtistas.Visible = SessionManager.HasPatente(Patente.Catalogo);*/
                    aServicios.Visible = true;
                    aArtistas.Visible = true;
                    aMisPedidos.Visible = SessionManager.HasPatente(Patente.GestionPedidos);
                    aFinanzas.Visible = SessionManager.HasPatente(Patente.MisFinanzas);

                    // Zona de Gestión / Administración (según patentes de seguridad)
                    aListadoUsuarios.Visible = SessionManager.HasPatente(Patente.GestionUsuarios);
                    aListadoPerfiles.Visible = SessionManager.HasPatente(Patente.GestionPerfiles);
                    aListadoServicios.Visible = SessionManager.HasPatente(Patente.GestionServicios);
                    aListadoObras.Visible = SessionManager.HasPatente(Patente.GestionObras);
                    aModeracionObras.Visible = SessionManager.HasPatente(Patente.ModeracionObras);
                    aGestionFinanciera.Visible = SessionManager.HasPatente(Patente.GestionFinanciera);
                    aListadoDisputas.Visible = SessionManager.HasPatente(Patente.GestionDisputas);
                    aRespaldos.Visible = SessionManager.HasPatente(Patente.Respaldos);
                    aAuditoriaEventos.Visible = SessionManager.HasPatente(Patente.AuditoriaEventos);
                }

                bool modoContingencia = SessionManager.EsContingencia && Session["Inconsistencias"] != null;

                if (modoContingencia)
                {
                    // Solo se puede volver a Reparación, Respaldos y cerrar sesión
                    //aMenu.Visible = false;
                    aServicios.Visible = false;
                    aArtistas.Visible = false;
                    aPerfil.Visible = false;
                    aMisPedidos.Visible = false;
                    aFinanzas.Visible = false;
                    aListadoUsuarios.Visible = false;
                    aListadoPerfiles.Visible = false;
                    aListadoServicios.Visible = false;
                    aListadoObras.Visible = false;
                    aModeracionObras.Visible = false;
                    aGestionFinanciera.Visible = false;
                    aListadoDisputas.Visible = false;
                    aAuditoriaEventos.Visible = false;
                    aRespaldos.Visible = false;
                    aLogin.Visible = false;
                    aRegistro.Visible = false;
                    ctrlLogout.Visible = true;
                    aReparacion.Visible = true;
                }
            }
        }

        /*protected void btnCambiarIdioma_Click(object sender, EventArgs e)
        {
            Language newLang = btnCambiarIdioma.Text == "Cambiar a Inglés" ? Language.en : Language.es;

            // 1. Cambiamos el idioma visualmente de inmediato para la petición actual
            languageManager.ChangeLanguage(newLang);

            // 2. Verificamos si hay un usuario logueado o es un visitante anónimo
            if (SessionManager.IsLogged)
            {
                // Si está logueado: Guardamos en su entidad, actualizamos en la BD y registramos auditoría
                SessionManager.Language = newLang;

                UsuarioBLL usuarioBLL = new UsuarioBLL();
                usuarioBLL.Update(SessionManager.User);
                EventoBLL.Insert(Operacion.CambiarIdioma);
            }
            else
            {
                // Si NO está logueado (Visitante / Invitado): Guardamos en la variable offline de su sesión
                SessionManager.OfflineLanguage = newLang;
            }

            // Forzamos la recarga limpia de la página actual para que el observador pinte todo traducido al instante
            Response.Redirect(Request.RawUrl, true);
        }*/
        protected void ctrlIdioma_IdiomaCambiado(object sender, IdiomaEventArgs e)
        {
            //languageManager.ChangeLanguage(e.Idioma);
        }

        private void MarcarMenuActivo()
        {
            // Obtener el nombre del archivo de la página actual (ej: "Login.aspx")
            string paginaActual = Path.GetFileName(Request.Url.AbsolutePath);

            // Recorrer los controles dentro del navPrincipal
            foreach (Control control in navPrincipal.Controls)
            {
                if (control is HtmlAnchor enlace)
                {
                    // Si el atributo href del 'a' contiene el nombre de la página actual
                    if (enlace.HRef.EndsWith(paginaActual, StringComparison.OrdinalIgnoreCase))
                    {
                        // Agregar la clase de acento para destacar el ítem seleccionado
                        enlace.Attributes["class"] = "sa-nav-link sa-nav-link-accent";
                    }
                    else
                    {
                        // Mantener la clase base estándar
                        enlace.Attributes["class"] = "sa-nav-link";
                    }
                }
            }
        }

        private void CargarDatosUsuario()
        {
            // Valida si existe una sesión activa
            if (SessionManager.User != null)
            {
                // Muestra el contenedor con la información del usuario
                pnlUserInfo.Visible = true;

                // Asigna el nombre de usuario y el rol solicitado
                litUsername.Text = SessionManager.User.Username; // Ajusta la propiedad según tu entidad (ej: Username, Email, etc.)
                string rolNombre = SessionManager.User.NombreRol;
                litRol.Text = languageObserver != null ? languageObserver.GetTranslation(rolNombre) : rolNombre;
                // Opcional: Ocultar botones de login y registro si ya inició sesión
                if (aLogin != null) aLogin.Visible = false;
                if (aRegistro != null) aRegistro.Visible = false;
            }
            else
            {
                // Oculta el contenedor si no hay sesión activa
                pnlUserInfo.Visible = false;
                //if (aLogout != null) aLogout.Visible = false;
                if (ctrlLogout != null) ctrlLogout.Visible = false;
            }
        }
    }
}