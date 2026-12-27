using BE;
using DAL;
using Services;
using Services.Exceptions;
using System;
using System.Web;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace BLL
{
    public class UsuarioBLL
    {
        UsuarioDAL usuarioDAL;

        public UsuarioBLL()
        {
            usuarioDAL = new UsuarioDAL();
        }

        private static readonly string[] RolesIndispensables = { "Contingencia", "Administrador", "Webmaster" };

        private bool EsUltimoDeSuRol(UsuarioBE u)
        {
            if (u == null || !u.Activo || !RolesIndispensables.Contains(u.NombreRol))
                return false;

            return !usuarioDAL.GetAll().Any(o =>
                o.ID != u.ID && o.Activo && o.NombreRol == u.NombreRol);
        }

        public void Insert(UsuarioBE pUsuario)
        {
            ValidarDatosUsuario(pUsuario);
            ValidarFortalezaPassword(pUsuario.Password);

            if (usuarioDAL.GetByUsername(pUsuario.Username) != null)
                throw new Exception("El nombre de usuario ya está en uso.");

            pUsuario.Password = CryptoManager.Hash(pUsuario.Password);
            pUsuario.Idioma = Language.es;
            if (pUsuario.Rol == null)
                throw new Exception("El usuario debe tener un rol asignado.");
            pUsuario.Correo = pUsuario.Correo;
            usuarioDAL.Insert(pUsuario);

            UsuarioBE usuarioInsertado = usuarioDAL.GetByUsername(pUsuario.Username);
            if (usuarioInsertado != null)
            {
                pUsuario.ID = usuarioInsertado.ID;
            }

            string detalleId = EventoBLL.FormatearDetalleId(pUsuario.ID);

            if (SessionManager.IsLogged)
                EventoBLL.Insert(Operacion.RegistrarUsuario, null, detalleId);
            else
                EventoBLL.Insert(Operacion.RegistrarUsuario, pUsuario.Username, detalleId);
            new DigitoVerificadorBLL().UpdateDV(pUsuario.ID.ToString(), "Usuario");
        }

        private static readonly string[] RolesPermitidos = { "Artista", "Cliente" };//Acá se ponen los roles q existen. Es mejor usar un enum para esto asi no depende del idioma.

        // Registro público: solo permite los roles de la lista
        public void Registrar(UsuarioBE pUsuario, string nombreRol, DatosFiscalesBE datosFiscales)
        {
            if (string.IsNullOrWhiteSpace(pUsuario.Nombre) || string.IsNullOrWhiteSpace(pUsuario.Apellido) ||
                string.IsNullOrWhiteSpace(pUsuario.Correo) || string.IsNullOrWhiteSpace(pUsuario.Username) ||
                string.IsNullOrWhiteSpace(pUsuario.Password))
                throw new Exception("Existen campos obligatorios vacíos.");

            // El dropdown se puede manipular desde el navegador: se valida acá también
            if (!RolesPermitidos.Contains(nombreRol))
                throw new Exception("El perfil seleccionado no es válido.");

            PermisoCompuesto rol = new FamiliaBLL().GetRoleByName(nombreRol);
            if (rol == null)
                throw new Exception("El rol no existe en el sistema.");

            if (usuarioDAL.GetByUsername(pUsuario.Username) != null)
                throw new Exception("El nombre de usuario ya está en uso.");

            if (usuarioDAL.VerificarCorreoExiste(pUsuario.Correo))
                throw new Exception("El correo ya está registrado.");

            // Validar datos fiscales ANTES de insertar el usuario
            bool esArtista = nombreRol == "Artista"; 
            
            var fiscalBLL = new DatosFiscalesBLL();
            fiscalBLL.Validar(datosFiscales, esArtista); 
            
            pUsuario.Rol = rol;
            Insert(pUsuario);

            fiscalBLL.Crear(pUsuario.ID, datosFiscales, esArtista);
        }

        private void ValidarDatosUsuario(UsuarioBE u)
        {
            u.Nombre = u.Nombre?.Trim();
            u.Apellido = u.Apellido?.Trim();
            u.Correo = u.Correo?.Trim();
            u.Username = u.Username?.Trim();

            if (string.IsNullOrEmpty(u.Nombre) || string.IsNullOrEmpty(u.Apellido) ||
                string.IsNullOrEmpty(u.Correo) || string.IsNullOrEmpty(u.Username))
                throw new Exception("Existen campos obligatorios vacíos.");

            // Letras (con tildes y ñ), separadas por un espacio, apóstrofo o guion
            const string soloLetras = @"^\p{L}+([ '\-]\p{L}+)*$";

            if (u.Nombre.Length < 2 || u.Nombre.Length > 50 || !Regex.IsMatch(u.Nombre, soloLetras))
                throw new Exception("El nombre solo puede contener letras (2 a 50).");

            if (u.Apellido.Length < 2 || u.Apellido.Length > 50 || !Regex.IsMatch(u.Apellido, soloLetras))
                throw new Exception("El apellido solo puede contener letras (2 a 50).");

            if (u.Correo.Length > 100 || !Regex.IsMatch(u.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("El correo no tiene un formato válido.");

            if (!Regex.IsMatch(u.Username, @"^[a-zA-Z0-9._\-]{4,30}$"))
                throw new Exception("El usuario debe tener 4 a 30 caracteres: letras, números, punto o guion.");
        }

        public bool ExisteCorreo(string correoPlano)
        {
            return usuarioDAL.VerificarCorreoExiste(correoPlano);
            //return false;
        }

        public UsuarioBE GetById(int id)
        {
            return usuarioDAL.GetByUsuarioId(id);
        }

        public void Update(UsuarioBE entity)
        {
            ValidarDatosUsuario(entity);
            // 1.Obtener el estado actual del usuario en la base de datos antes de pisarlo
            UsuarioBE usuarioActual = usuarioDAL.GetByUsuarioId(entity.ID);

            bool cambioUsername = usuarioActual != null && !string.Equals(usuarioActual.Username, entity.Username, StringComparison.Ordinal);

            if (usuarioActual != null)
            {
                ValidarCuentaTecnicaInmutable(usuarioActual, entity);

                bool dejaElRol = !entity.Activo ||
                 entity.Rol == null || entity.Rol.Codigo != usuarioActual.Rol.Codigo;

                if (dejaElRol && EsUltimoDeSuRol(usuarioActual))
                    throw new Exception("Debe existir al menos un Administrador y un Webmaster habilitados.");

                // ==========================================
                // VALIDACIÓN 1: Evitar auto-modificación de rol
                // ==========================================
                if (SessionManager.IsLogged && SessionManager.User.ID == entity.ID)
                {
                    if (usuarioActual.Rol != null && entity.Rol != null && usuarioActual.Rol.Codigo != entity.Rol.Codigo)
                    {
                        throw new Exception("No puedes modificar tu propio rol de usuario.");
                    }
                }

                // ==========================================
                // VALIDACIÓN 2: Evitar auto-bloqueo manual
                // ==========================================
                if (SessionManager.IsLogged && SessionManager.User.ID == entity.ID)
                {
                    // Si antes NO estaba bloqueado y ahora se pretende bloquear
                    if (!usuarioActual.Bloqueo && entity.Bloqueo)
                    {
                        throw new Exception("No puedes bloquear tu propia cuenta de usuario.");
                    }
                }

                // ==========================================
                // VALIDACIÓN 3: Evitar auto-desactivación
                // ==========================================
                if (usuarioActual.Activo && !entity.Activo)
                {
                    // Evitar auto-desactivación
                    if (SessionManager.IsLogged && SessionManager.User.ID == entity.ID)
                    {
                        throw new Exception("No puedes desactivar tu propia cuenta de usuario.");
                    }

                    // No permitir desactivar si tiene pedidos activos o en curso
                    ValidarSinPedidosEnCurso(usuarioActual.ID);

                    // Si posee la patente de gestión de usuarios, verificar que no sea el último
                    if (PoseePermisoGestionUsuarios(usuarioActual))
                    {
                        int totalAdmins = ContarUsuariosActivosConGestionUsuarios();
                        if (totalAdmins <= 1)
                        {
                            throw new Exception("No se puede desactivar al único administrador o gestor de usuarios activo del sistema.");
                        }
                    }
                }

                if (cambioUsername)
                {
                    if (string.IsNullOrWhiteSpace(entity.Username))
                        throw new Exception("El nombre de usuario es obligatorio.");

                    var existente = usuarioDAL.GetByUsername(entity.Username);
                    if (existente != null && existente.ID != entity.ID)
                        throw new Exception("El nombre de usuario ya está en uso.");
                }
            }
            // El BE trae el correo descifrado: se cifra solo para guardarlo
            usuarioDAL.Update(entity);
            //finally { entity.Correo = correoPlano; }

            // Si se editó a sí mismo, la sesión debe tener el username nuevo ANTES de registrar el evento
            if (cambioUsername && SessionManager.IsLogged && SessionManager.User.ID == entity.ID)
                SessionManager.User.Username = entity.Username;

            EventoBLL.Insert(Operacion.ModificarUsuario, null, EventoBLL.FormatearDetalleId(entity.ID));
            new DigitoVerificadorBLL().UpdateDV(entity.ID.ToString(), "Usuario");

            // Solo si cambió el username
            /*if (cambioUsername)
                EventoBLL.RecalcularDVPorCambioUsername(entity.Username);*/
        }

        private static void ValidarCuentaTecnicaInmutable(UsuarioBE usuarioActual, UsuarioBE entity)
        {
            if (usuarioActual == null || entity == null)
                return;

            string emergencyUser = "EmergencyUser";
            string webmasterUser = "WebmasterUser";

            bool esCuentaTecnica =
                (!string.IsNullOrWhiteSpace(emergencyUser) &&
                 string.Equals(usuarioActual.Username, emergencyUser, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(webmasterUser) &&
                 string.Equals(usuarioActual.Username, webmasterUser, StringComparison.OrdinalIgnoreCase));

            if (!esCuentaTecnica)
                return;

            bool cambioUsername = !string.Equals(usuarioActual.Username, entity.Username, StringComparison.Ordinal);
            bool cambioRol = (usuarioActual.Rol?.Codigo ?? 0) != (entity.Rol?.Codigo ?? 0);

            if (cambioUsername || cambioRol)
                throw new Exception("No se puede modificar el nombre de usuario ni el rol de una cuenta técnica del sistema.");
        }

        public void Delete(UsuarioBE usuario)
        {
            if (EsUltimoDeSuRol(usuario))
                throw new Exception("Debe existir al menos un Administrador y un Webmaster habilitados.");

            if (PoseePermisoGestionUsuarios(usuario))
            {
                int totalAdmins = ContarUsuariosActivosConGestionUsuarios();
                if (totalAdmins <= 1)
                {
                    throw new Exception("No puedes eliminar tu cuenta porque eres el único administrador activo del sistema. Debes transferir los permisos a otro usuario antes.");
                }
            }
            ValidarSinPedidosEnCurso(usuario.ID);

            usuarioDAL.Delete(usuario.Username);
            EventoBLL.Insert(Operacion.DesactivarUsuario, null, EventoBLL.FormatearDetalleId(usuario.ID));
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        public void DesactivarUsuario(UsuarioBE usuario)
        {
            if (!usuario.Activo)
                throw new Exception("UserAlreadyDeactivated");

            // Validar que el admin no se esté borrando a sí mismo desde el listado
            if (SessionManager.IsLogged && SessionManager.User.Username.Equals(usuario.Username, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("No puedes eliminar o desactivar tu propia cuenta desde el panel de administración.");
            }

            Delete(usuario);
        }

        public void EliminarCuenta(UsuarioBE usuario)
        {
            if (!usuario.Activo)
                throw new Exception("UserAlreadyDeactivated");

            Delete(usuario);
        }

        private bool PoseePermisoGestionUsuarios(UsuarioBE usuario)
        {
            if (usuario == null || usuario.Rol == null) return false;

            // Usamos una función recursiva o iterativa para verificar si en los hijos del rol/familia se encuentra la patente "GestionUsuarios"
            return VerificarPermisoRecursivo(usuario.Rol, "GestionUsuarios");
        }

        private bool VerificarPermisoRecursivo(Permiso permiso, string nombrePatenteBuscada)
        {
            if (permiso == null) return false;

            // Si es una patente simple y coincide el nombre
            if (permiso.Nombre.Equals(nombrePatenteBuscada, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Si es un permiso compuesto (familia), recorremos sus hijos
            if (permiso is PermisoCompuesto compuesto && compuesto.Hijos != null)
            {
                foreach (var hijo in compuesto.Hijos)
                {
                    if (VerificarPermisoRecursivo(hijo, nombrePatenteBuscada))
                        return true;
                }
            }

            return false;
        }

        private int ContarUsuariosActivosConGestionUsuarios()
        {
            var todosLosUsuarios = usuarioDAL.GetAll();
            int contador = 0;

            foreach (var u in todosLosUsuarios)
            {
                // Solo contamos los usuarios activos
                if (u.Activo && !u.Bloqueo)
                {
                    if (PoseePermisoGestionUsuarios(u))
                    {
                        contador++;
                    }
                }
            }
            return contador;
        }

        public void UpdateBloqueo(string username, bool bloqueado)
        {
            UsuarioBE user = GetByUsername(username);
            if (user != null)
            {
                user.Bloqueo = bloqueado;
                Update(user);
            }
        }

        public void UpdateActivo(string username, bool activo)
        {
            UsuarioBE user = GetByUsername(username);
            if (user != null)
            {
                user.Activo = activo;
                Update(user);
            }
        }

        public List<UsuarioBE> GetAll()
        {
            return usuarioDAL.GetAll();
        }

        public UsuarioBE GetByUsername(string pUsername)
        {
            return usuarioDAL.GetByUsername(pUsername);
        }

        public bool ValidarUsuario(string username, string nombre, string correo)
        {
            return usuarioDAL.Validate(username, nombre, correo);
        }

        public void Bloquear(string pUsername, int id)//Esto es solo cuando el usuario se bloquea por intentos, no cuando el admin lo bloquea
        {
            usuarioDAL.Block(pUsername);

            UsuarioBE usuarioSistema = new UsuarioBE { Username = pUsername };

            EventoBLL.Insert(Operacion.BloquearUsuario, pUsername, EventoBLL.FormatearDetalleId(id));
            new DigitoVerificadorBLL().UpdateDV(id.ToString(), "Usuario");
        }

        public void DesbloquearUsuario(UsuarioBE usuario)//NO SE USA
        {
            if (!usuario.Bloqueo)
                throw new Exception("UserNotBlocked");

            usuario.Bloqueo = false;
            GeneratePassword(usuario);
            usuarioDAL.Update(usuario);
            EventoBLL.Insert(Operacion.DesbloquearUsuario, null, EventoBLL.FormatearDetalleId(usuario.ID));
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        // El correo se pasa en el mismo formato que en la version anterior
        public void ChangePassword(string correo, string nuevaPassword)
        {
            var user = usuarioDAL.GetByCorreo(correo);

            ValidarFortalezaPassword(nuevaPassword);

            var pass = CryptoManager.Hash(nuevaPassword);
            usuarioDAL.ChangePassword(correo, pass);
            if (user != null)
            {
                EventoBLL.Insert(Operacion.CambiarClave, null, EventoBLL.FormatearDetalleId(user.ID));
                new DigitoVerificadorBLL().UpdateDV(user.ID.ToString(), "Usuario");
            }
        }

        public void ActivarUsuario(UsuarioBE usuario)
        {
            if (usuario.Activo)
                throw new Exception("UserAlreadyActivated");

            usuario.Activo = true;
            usuarioDAL.Update(usuario);
            EventoBLL.Insert(Operacion.ActivarUsuario, null, EventoBLL.FormatearDetalleId(usuario.ID));
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        public UsuarioBE Login(string pUsername, string pPassword)
        {
            if (SessionManager.IsLogged)
            {
                throw new LoginException(LoginErrorType.SessionAlreadyStarted);
            }

            var user = usuarioDAL.GetByUsername(pUsername) ?? throw new LoginException(LoginErrorType.InvalidUsername);

            if (user.Bloqueo == true)
            {
                throw new LoginException(LoginErrorType.UserBlocked);
            }

            if (user.Activo == false)
            {
                throw new LoginException(LoginErrorType.UserInactive);
            }

            // Validar Contraseña
            if (!CryptoManager.Hash(pPassword).Equals(user.Password))
            {
                // Registrar intento fallido en BD y actualizar DV
                int intentos = RegistrarIntentoFallido(pUsername);

                if (intentos >= 3)
                {
                    throw new LoginException(LoginErrorType.MaxLoginAttemptsExceeded);
                }

                throw new LoginException(LoginErrorType.InvalidPassword);
            }
            else
            {
                // Si la clave es correcta, reiniciar el contador de intentos en la BD
                ResetearIntentos(pUsername);

                SessionManager.Login(user);
                EventoBLL.Insert(Operacion.Login);
                return user;
            }
        }

        public static void Logout()
        {
            if (!SessionManager.IsLogged)
                throw new Exception("No hay sesión iniciada");
            // El usuario de contingencia no existe en la BD: no se registra evento
            if (!SessionManager.EsContingencia)
            {
                EventoBLL.Insert(Operacion.Logout);
            }
            SessionManager.Logout();
        }

        public int RegistrarIntentoFallido(string username)
        {
            // Llama al DAL para incrementar el contador en la BD y obtener el número actual de intentos
            int intentosActuales = usuarioDAL.IncrementarIntentos(username);

            // Actualiza el Dígito Verificador de la tabla Usuario
            UsuarioBE user = usuarioDAL.GetByUsername(username);
            if (user != null)
            {
                new DigitoVerificadorBLL().UpdateDV(user.ID.ToString(), "Usuario");

                // Si llegó al límite de intentos, lo bloquea automáticamente desde la BLL
                if (intentosActuales >= 3)
                {
                    Bloquear(username, user.ID);
                }
            }

            return intentosActuales;
        }

        public void ResetearIntentos(string username)
        {
            usuarioDAL.ResetearIntentos(username);

            UsuarioBE user = usuarioDAL.GetByUsername(username);
            if (user != null)
            {
                new DigitoVerificadorBLL().UpdateDV(user.ID.ToString(), "Usuario");
            }
        }

        // Antes: Dni + Apellido. Ahora: Username + Apellido
        public string GeneratePassword(UsuarioBE pUsuario)
        {
            string password = pUsuario.Username + pUsuario.Apellido;
            return CryptoManager.Hash(password);
        }

        public PermisoCompuesto CrearRolContingencia()
        {
            PermisoCompuesto rolContingencia = new PermisoCompuesto("Contingencia", Tipo.Rol)
            {
                Codigo = 1,
                Activo = true
            };

            PermisoSimple patenteRespaldos = new PermisoSimple(Patente.Respaldos.ToString(), Tipo.Patente)
            {
                Codigo = 2,
                Activo = true
            };

            PermisoSimple patenteReparacion = new PermisoSimple(Patente.Reparacion.ToString(), Tipo.Patente)
            {
                Codigo = 3,
                Activo = true
            };

            rolContingencia.Add(patenteRespaldos);
            rolContingencia.Add(patenteReparacion);

            return rolContingencia;
        }

        public PermisoCompuesto CrearRolWebmaster()
        {
            PermisoCompuesto rolWebmaster = new PermisoCompuesto("Webmaster", Tipo.Rol)
            {
                Codigo = 4,
                Activo = true
            };

            PermisoSimple patenteReparacion = new PermisoSimple(Patente.Reparacion.ToString(), Tipo.Patente)
            {
                Codigo = 5,
                Activo = true
            };

            PermisoSimple patenteRespaldos = new PermisoSimple(Patente.Respaldos.ToString(), Tipo.Patente)
            {
                Codigo = 6,
                Activo = true
            };

            rolWebmaster.Add(patenteReparacion);
            rolWebmaster.Add(patenteRespaldos);

            return rolWebmaster;
        }

        public void ActualizarCorreo(string username, string nuevoCorreoPlano)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("El nombre de usuario es obligatorio.", nameof(username));

            if (string.IsNullOrWhiteSpace(nuevoCorreoPlano))
                throw new ArgumentException("El correo es obligatorio.", nameof(nuevoCorreoPlano));

            UsuarioBE usuario = usuarioDAL.GetByUsername(username);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario '{username}'.");

            //string correoCifrado = CryptoManager.Encrypt(nuevoCorreoPlano.Trim());

            usuarioDAL.ActualizarCorreoPorUsername(username, nuevoCorreoPlano.Trim());

            EventoBLL.Insert(Operacion.ModificarUsuario, usuario.Username);
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        public void EncryptAllUserEmails()
        {
            List<UsuarioBE> usuarios = new UsuarioBLL().GetAll();

            foreach (var usuario in usuarios)
            {
                if (!string.IsNullOrEmpty(usuario.Correo))
                {
                    //usuario.Correo = CryptoManager.Encrypt(usuario.Correo);

                    usuarioDAL.Update(usuario);

                    new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
                }
            }
        }

        public void ActualizarPassword(string email, string nuevaPassword)
        {
            UsuarioDAL dal = new UsuarioDAL();

            // 1. Cifrar el correo para buscarlo en la base de datos de forma segura
            //string emailCifrado = CryptoManager.Encrypt(email);

            // 2. Obtener el usuario por su correo antes de modificarlo (necesitamos su ID para el DV)
            UsuarioBE usuario = dal.GetByCorreo(email);

            if (usuario == null)
            {
                throw new Exception("No se encontró un usuario asociado a este correo.");
            }

            ValidarFortalezaPassword(nuevaPassword);

            // 3. Generar el hash de la nueva contraseña
            string passwordHash = CryptoManager.Hash(nuevaPassword);

            // 4. Actualizar la pass, poner intentos en 0 y bloqueo en false (puedes usar el email cifrado o su ID)
            dal.ActualizarPasswordYDesbloquear(email, passwordHash);

            // 5. OBLIGATORIO: Registrar el evento en la bitácora con la nueva firma
            EventoBLL.Insert(Operacion.CambiarClave, usuario.Username, EventoBLL.FormatearDetalleId(usuario.ID));

            // 6. OBLIGATORIO: Actualizar el Dígito Verificador (DVH/DVV) de la tabla Usuario usando el ID
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        public void CambiarClave(int usuarioId, string claveActual, string claveNueva)
        {
            // 1. Obtener el usuario actual de la base de datos
            UsuarioBE usuario = usuarioDAL.GetByUsuarioId(usuarioId);
            if (usuario == null)
                throw new Exception("No se encontró el usuario en el sistema.");

            // 2. Validar que la contraseña actual ingresada sea correcta (aplicando Hash)
            string hashActual = CryptoManager.Hash(claveActual);
            if (usuario.Password != hashActual)
            {
                throw new Exception("La contraseña actual es incorrecta.");
            }

            ValidarFortalezaPassword(claveNueva);

            // 3. Hashear y actualizar la nueva contraseña
            usuario.Password = CryptoManager.Hash(claveNueva);
            usuarioDAL.Update(usuario);

            // 4. Registrar evento de seguridad y actualizar el dígito verificador
            EventoBLL.Insert(Operacion.CambiarClave, null, EventoBLL.FormatearDetalleId(usuario.ID));
            new DigitoVerificadorBLL().UpdateDV(usuario.ID.ToString(), "Usuario");
        }

        private void ValidarFortalezaPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                throw new Exception("La contraseña debe tener al menos 8 caracteres.");
            }

            bool tieneMinuscula = password.Any(char.IsLower);
            bool tieneMayuscula = password.Any(char.IsUpper);
            bool tieneDigito = password.Any(char.IsDigit);
            // Definimos qué caracteres se consideran especiales
            bool tieneEspecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            if (!tieneMinuscula || !tieneMayuscula || !tieneDigito || !tieneEspecial)
            {
                throw new Exception("La contraseña debe contener al menos una letra mayúscula, una minúscula, un número y un carácter especial.");
            }
        }

        private void ValidarSinPedidosEnCurso(int usuarioId)
        {
            if (new PedidoBLL().ExistePedidoEnCursoPorUsuario(usuarioId))
            {
                throw new Exception("No se puede desactivar el usuario porque tiene pedidos activos o en curso.");
            }
        }

        public string GenerarYEnviarEnlaceRecuperacion(string email, string urlBase)
        {
            UsuarioDAL dal = new UsuarioDAL();
            if (!dal.VerificarCorreoExiste(email))
                throw new Exception("El correo ingresado no se encuentra registrado.");

            string token = Guid.NewGuid().ToString();

            // urlBase ya termina en "/"
            string urlRecuperacion = urlBase + "NuevaPassword.aspx?token=" + token;

            CorreoService.Enviar(TipoCorreo.RecuperacionClave,
                new DatosCorreo { Destinatario = email, Enlace = urlRecuperacion });

            UsuarioBE user = dal.GetByCorreo(email);
            if (user != null)
                EventoBLL.Insert(Operacion.SolicitarRecuperacionPassword, user.Username);

            return token;
        }

        private void EnviarCorreoGmail(string destinatario, string enlace)
        {
            string remitente = "safeart.soporte@gmail.com"; //Test
            //string remitente = "safeart.soporte@gmail.com";
            string password = "sqat lnzg litw oilm";

            MailMessage mensaje = new MailMessage();
            mensaje.To.Add(destinatario);
            mensaje.From = new MailAddress(remitente, TranslationService.Translate("Soporte SafeArt"));
            mensaje.Subject = TranslationService.Translate("Restablecer contraseña - SafeArt");

            // Traducimos cada parte usando exactamente el texto original como clave
            string saludo = TranslationService.Translate("Hola,");
            string cuerpoSolicitud = TranslationService.Translate("Has solicitado restablecer tu contraseña. Haz clic en el siguiente enlace para continuar:");
            string avisoIgnorar = TranslationService.Translate("Si no lo solicitaste, ignora este mensaje.");

            // Unimos todo de forma limpia en C#
            mensaje.Body = $"{saludo}\n\n{cuerpoSolicitud}\n\n{enlace}\n\n{avisoIgnorar}";
            mensaje.IsBodyHtml = false;

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(remitente, password);
                smtp.Send(mensaje);
            }

            /*SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(remitente, password);
            smtp.EnableSsl = true;

            smtp.Send(mensaje);*/
        }

        // Mail con PDF adjunto (comprobantes de pago)
        public void EnviarCorreoConAdjunto(string destinatario, string asunto, string cuerpo, string nombreAdjunto, byte[] adjunto)
        {
            string remitente = "santiagodanielbravo918@gmail.com"; //Test
            string password = "fgum uwoo qdws gieg";

            using (var mensaje = new MailMessage())
            using (var ms = new System.IO.MemoryStream(adjunto))
            {
                mensaje.To.Add(destinatario);
                mensaje.From = new MailAddress(remitente, TranslationService.Translate("Soporte SafeArt"));
                mensaje.Subject = asunto;
                mensaje.Body = cuerpo;
                mensaje.IsBodyHtml = false;
                mensaje.Attachments.Add(new Attachment(ms, nombreAdjunto, "application/pdf"));

                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(remitente, password);
                smtp.EnableSsl = true;
                smtp.Send(mensaje);
            }
        }

        public void EnviarCorreo(string destinatario, string asunto, string cuerpo)
        {
            string remitente = "santiagodanielbravo918@gmail.com"; // Test
            string password = "fgum uwoo qdws gieg";

            using (var mensaje = new MailMessage())
            {
                mensaje.To.Add(destinatario);
                mensaje.From = new MailAddress(remitente, TranslationService.Translate("Soporte SafeArt"));
                mensaje.Subject = asunto;
                mensaje.Body = cuerpo;
                mensaje.IsBodyHtml = false;

                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(remitente, password);
                smtp.EnableSsl = true;
                smtp.Send(mensaje);
            }
        }
    }
}