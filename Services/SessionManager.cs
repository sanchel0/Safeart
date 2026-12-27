using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Services
{
    public class SessionManager
    {
        private const string UsuarioKey = "User";
        private const string PatentesKey = "UserPatentes";
        private static SessionManager _instance;
        private static UsuarioBE _user;
        private static bool isTest = true;
        
        private SessionManager() { }

        public static UsuarioBE User
        {
            get => HttpContext.Current.Session[UsuarioKey] as UsuarioBE;
            set
            {
                HttpContext.Current.Session[UsuarioKey] = value;
                if (value != null)
                {
                    // Cargar todas las patentes del usuario cuando se setea
                    HttpContext.Current.Session[PatentesKey] = GetPatentesUsuario(value);
                }
            }
        }

        public static Language Language
        {
            get
            {
                if (IsLogged && User != null)
                    return User.Idioma;

                return OfflineLanguage;
            }
            set
            {
                if (IsLogged && User != null)
                {
                    User.Idioma = value;
                }
                OfflineLanguage = value; // Guarda también en offline para mantener sincronía
            }
        }

        public static Language OfflineLanguage
        {
            get
            {
                if (HttpContext.Current.Session["OfflineLanguage"] == null)
                    HttpContext.Current.Session["OfflineLanguage"] = Language.es; // idioma por defecto

                return (Language)HttpContext.Current.Session["OfflineLanguage"];
            }
            set
            {
                HttpContext.Current.Session["OfflineLanguage"] = value;
            }
        }

        public static SessionManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SessionManager();
            }
            return _instance;
        }

        public static UsuarioBE GetUser()
        {
            if (!isTest)
                return _user;
            else
                return null;
        }

        public static bool EsContingencia
        {
            get
            {
                return IsLogged
                    && HttpContext.Current.Session["Inconsistencias"] != null;
            }
        }

        /*public static bool EsContingencia
        {
            get
            {
                return IsLogged && User != null && User.Rol != null
                    && User.Rol.Nombre == "Contingencia";
            }
        }*/

        public static void Login(UsuarioBE pUsuario)
        {
            User = pUsuario;
        }

        public static void Logout()
        {
            HttpContext.Current.Session.Remove(UsuarioKey);
            HttpContext.Current.Session.Remove(PatentesKey);
            HttpContext.Current.Session.Abandon();
        }

        public static bool IsLogged => User != null;

        public static List<string> Patentes =>
        HttpContext.Current.Session[PatentesKey] as List<string>;

        private static List<string> GetPatentesUsuario(UsuarioBE usuario)
        {
            var lista = new List<string>();

            if (usuario?.Rol != null && usuario.Rol.Activo && usuario.Rol.Hijos != null)
            {
                foreach (var permiso in usuario.Rol.Hijos)
                {
                    CargarPatentesRecursivo(permiso, lista);
                }
            }

            return lista;
        }

        private static void CargarPatentesRecursivo(Permiso permiso, List<string> lista)
        {
            if (permiso == null) return;

            // VALIDACIÓN CRUCIAL: Si el permiso (rol, familia o patente) está inactivo, se ignora por completo esta rama
            if (!permiso.Activo) return;

            if (permiso is PermisoSimple)
            {
                if (!lista.Contains(permiso.Nombre, StringComparer.InvariantCultureIgnoreCase))
                    lista.Add(permiso.Nombre);
            }
            else if (permiso is PermisoCompuesto compuesto)
            {
                foreach (var hijo in compuesto.Hijos)
                {
                    CargarPatentesRecursivo(hijo, lista);
                }
            }
        }

        public static bool HasPatente(Patente patente)
        {
            var patentes = Patentes;

            if (patentes == null)
                return false;

            return patentes.Any(p =>
                p.Replace(" ", "")
                 .Equals(patente.ToString(), StringComparison.InvariantCultureIgnoreCase));
        }
    }
}
