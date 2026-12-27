using BE;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace Safeart
{
    public class BasePage : System.Web.UI.Page
    {
        private LanguageObserver languageObserver;

        // Propiedad virtual opcional. Si la página es pública, devuelve null por defecto.
        protected virtual Patente? PatenteRequerida => null;
        protected virtual bool EvitarCacheNavegador => true;
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (EvitarCacheNavegador)
            {
                /*Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();
                Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));*/
            }

            // 1. Idioma automático (Observer)
            languageObserver = new LanguageObserver(this);
            LanguageManager.Instance.RegisterObserver(languageObserver);

            // Aplicar el idioma unificado actual
            LanguageManager.Instance.ChangeLanguage(SessionManager.Language);

            // 2. Seguridad unificada: Si la página define una patente, valida login y permisos
            if (PatenteRequerida.HasValue)
            {
                if (!SessionManager.IsLogged)
                {
                    Response.Redirect("~/Login.aspx", true);
                    return;
                }

                if (!SessionManager.HasPatente(PatenteRequerida.Value))
                {
                    Response.Redirect("~/AccessDenied.aspx", true);
                    return;
                }
            }
        }

        // Método helper para traducciones normales
        protected string Traducir(string key)
        {
            if (languageObserver != null)
            {
                return languageObserver.GetTranslation(key);
            }
            return key; // Fallback si por algo no está inicializado
        }

        // MÉTODO EXCLUSIVO PARA ERRORES Y EXCEPCIONES
        protected string TraducirError(string exceptionMessage)
        {
            if (string.IsNullOrWhiteSpace(exceptionMessage))
            {
                return ObtenerErrorGenerico();
            }

            // 1. Si el idioma actual es Español:
            if (SessionManager.Language == Language.es)
            {
                // Buscamos primero en el diccionario activo (es.json) por si es una clave tipo enum (ej. "InvalidPassword")
                Dictionary<string, string> dictEs = languageObserver != null
                    ? languageObserver.GetTranslationsDictionary()
                    : null;

                if (dictEs != null && dictEs.TryGetValue(exceptionMessage, out string traduccionEs) && !string.IsNullOrWhiteSpace(traduccionEs))
                {
                    return traduccionEs;
                }

                // Si no está en es.json, asumimos que ya es un texto en español (ej. "No se encontró el usuario.") y lo devolvemos tal cual
                return exceptionMessage;
            }

            // 2. Si el idioma es Inglés (o cualquier otro):
            Dictionary<string, string> dictEn = languageObserver != null
                ? languageObserver.GetEnglishTranslationsDictionary()
                : null;

            if (dictEn != null && dictEn.TryGetValue(exceptionMessage, out string traduccionEn) && !string.IsNullOrWhiteSpace(traduccionEn))
            {
                return traduccionEn;
            }

            // Si no está en en.json, devuelve el mensaje original
            return exceptionMessage;
        }
        /*protected string TraducirError(string exceptionMessage)
        {
            if (string.IsNullOrWhiteSpace(exceptionMessage))
            {
                return ObtenerErrorGenerico();
            }

            Dictionary<string, string> dictEn = languageObserver != null
                ? languageObserver.GetEnglishTranslationsDictionary()
                : null;

            // Si no está como key en en.json, no es un error controlado -> genérico en cualquier idioma
            if (dictEn == null || !dictEn.TryGetValue(exceptionMessage, out string traduccionEn))
            {
                return ObtenerErrorGenerico();
            }

            // Es un error controlado: en español devolvemos el mensaje original (la key)
            if (SessionManager.Language == Language.es)
            {
                return exceptionMessage;
            }

            return !string.IsNullOrWhiteSpace(traduccionEn) ? traduccionEn : ObtenerErrorGenerico();
        }*/

        private string ObtenerErrorGenerico()
        {
            string errorGenerico = Traducir("unexpectedError");
            if (errorGenerico == "unexpectedError")
            {
                return SessionManager.Language == Language.es
                    ? "Ocurrió un error inesperado en el sistema."
                    : "An unexpected error occurred in the system.";
            }

            return errorGenerico;
        }

        protected void BloquearVolverAtras(string urlDestino)
        {
            string script = "history.pushState(null, '', location.href);" +
                "window.onpopstate = function () { window.location.replace('" +
                HttpUtility.JavaScriptStringEncode(ResolveUrl(urlDestino)) + "'); };";
            ClientScript.RegisterStartupScript(GetType(), "bloquearAtras", script, true);
        }
    }
}