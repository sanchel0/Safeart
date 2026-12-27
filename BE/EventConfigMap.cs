using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class EventoConfig
    {
        public Modulo Modulo { get; }
        public Criticidad Criticidad { get; }

        public EventoConfig(Modulo modulo, Criticidad criticidad)
        {
            Modulo = modulo;
            Criticidad = criticidad;
        }
    }

    public static class EventConfigMap
    {
        private static readonly Dictionary<Operacion, EventoConfig> _map =
            new Dictionary<Operacion, EventoConfig>
        {
            // Usuario
            { Operacion.Login,              new EventoConfig(Modulo.Usuario, Criticidad.Baja) },
            { Operacion.Logout,             new EventoConfig(Modulo.Usuario, Criticidad.Baja) },
            { Operacion.CambiarClave,       new EventoConfig(Modulo.Usuario, Criticidad.Media) },
            { Operacion.CambiarIdioma,      new EventoConfig(Modulo.Usuario, Criticidad.Baja) },
            { Operacion.RegistrarUsuario,   new EventoConfig(Modulo.Usuario, Criticidad.Media) },
            { Operacion.ModificarUsuario,   new EventoConfig(Modulo.Usuario, Criticidad.Media) },
            { Operacion.DesactivarUsuario,  new EventoConfig(Modulo.Usuario, Criticidad.Alta) },
            { Operacion.BloquearUsuario,    new EventoConfig(Modulo.Usuario, Criticidad.Alta) },
            { Operacion.DesbloquearUsuario, new EventoConfig(Modulo.Usuario, Criticidad.Media) },
            { Operacion.ActivarUsuario,     new EventoConfig(Modulo.Usuario, Criticidad.Media) },
            { Operacion.SolicitarRecuperacionPassword, new EventoConfig(Modulo.Usuario, Criticidad.Media) },


            // Respaldos y dígitos verificadores
            { Operacion.Backup,             new EventoConfig(Modulo.Respaldos, Criticidad.Alta) },
            { Operacion.Restore,            new EventoConfig(Modulo.Respaldos, Criticidad.Critica) },
            { Operacion.RecalcularDVs,      new EventoConfig(Modulo.DigitoVerificador, Criticidad.Critica) },

            // Servicios
            { Operacion.AltaServicio,       new EventoConfig(Modulo.Servicio, Criticidad.Baja) },
            { Operacion.ModificarServicio,  new EventoConfig(Modulo.Servicio, Criticidad.Baja) },
            { Operacion.BajaServicio,       new EventoConfig(Modulo.Servicio, Criticidad.Media) },

            // Portafolio
            { Operacion.CargarObra,         new EventoConfig(Modulo.Portafolio, Criticidad.Baja) },
            { Operacion.ModificarObra,      new EventoConfig(Modulo.Portafolio, Criticidad.Baja) },
            { Operacion.EliminarObra,       new EventoConfig(Modulo.Portafolio, Criticidad.Media) },
            { Operacion.DarDeBajaObra,       new EventoConfig(Modulo.Portafolio, Criticidad.Media) },
            { Operacion.ReactivarObra,       new EventoConfig(Modulo.Portafolio, Criticidad.Media) },

            // Planes de suscripción
            { Operacion.CrearPlan,          new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Media) },
            { Operacion.ModificarPlan,      new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Media) },
            { Operacion.DesactivarPlan,     new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Alta) },
            { Operacion.PagarSuscripcion,   new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Alta) },
            { Operacion.CancelarSuscripcion,   new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Media) },
            { Operacion.ActivarPlan,        new EventoConfig(Modulo.PlanSuscripcion, Criticidad.Media) },


            // Pedidos
            { Operacion.SolicitarPedido,    new EventoConfig(Modulo.Pedido, Criticidad.Baja) },
            { Operacion.CalificarPedido,    new EventoConfig(Modulo.Pedido, Criticidad.Baja) },
            { Operacion.AceptarPedido,      new EventoConfig(Modulo.Pedido, Criticidad.Media) },
            { Operacion.RechazarPedido,     new EventoConfig(Modulo.Pedido, Criticidad.Media) },
            { Operacion.PresentarAvance,    new EventoConfig(Modulo.Pedido, Criticidad.Baja) },
            { Operacion.SolicitarRevision,  new EventoConfig(Modulo.Pedido, Criticidad.Baja) },
            { Operacion.AprobarEtapa,       new EventoConfig(Modulo.Pedido, Criticidad.Media) },
            { Operacion.CancelarPedido,     new EventoConfig(Modulo.Pedido, Criticidad.Alta) },
            { Operacion.AbrirDisputa,       new EventoConfig(Modulo.Pedido, Criticidad.Alta) },
            { Operacion.ResolverDisputa,    new EventoConfig(Modulo.Pedido, Criticidad.Alta) },
            { Operacion.PagarPedido,        new EventoConfig(Modulo.Pedido, Criticidad.Alta) },
            { Operacion.PagoRechazado,      new EventoConfig(Modulo.Pedido, Criticidad.Alta) },
            { Operacion.EnviarComprobante,  new EventoConfig(Modulo.Pedido, Criticidad.Baja) },
            { Operacion.RegistrarTransaccion,          new EventoConfig(Modulo.Pedido, Criticidad.Alta) },


            // Comisión
            { Operacion.ModificarComision,  new EventoConfig(Modulo.Comision, Criticidad.Critica) },

            // Perfiles (permisos, roles, familias)
            { Operacion.CrearPermiso,       new EventoConfig(Modulo.Perfiles, Criticidad.Media) },
            { Operacion.ModificarPermiso,   new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },
            { Operacion.EliminarPermiso,    new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },
            { Operacion.RegistrarRol,       new EventoConfig(Modulo.Perfiles, Criticidad.Media) },
            { Operacion.ModificarRol,       new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },
            { Operacion.EliminarRol,        new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },
            { Operacion.RegistrarFamilia,   new EventoConfig(Modulo.Perfiles, Criticidad.Media) },
            { Operacion.ModificarFamilia,   new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },
            { Operacion.EliminarFamilia,    new EventoConfig(Modulo.Perfiles, Criticidad.Alta) },

            // Errores y accesos
            { Operacion.BaseDatosEliminada,               new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaUsuario,            new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaPermisos,           new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaPermisosPermisos,   new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaEventos,            new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaHistorialBitacora,  new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaSuscripcion,        new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaDisputa,            new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaPlanSuscripcion,    new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaEscrow,             new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaTransaccion,        new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaPedido,             new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaComision,           new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaPago,               new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaObra,               new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaIntercambioArchivo, new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaServicio,           new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaArchivo,            new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaDigitosVerificadores, new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaDatosFiscales,        new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.InconsistenciaFactura,              new EventoConfig(Modulo.Error, Criticidad.Critica) },
            { Operacion.AccesoDenegado,                     new EventoConfig(Modulo.Error, Criticidad.Alta) },
            { Operacion.Error,                            new EventoConfig(Modulo.Error, Criticidad.Alta) },
            { Operacion.SesionYaIniciada,    new EventoConfig(Modulo.Error, Criticidad.Media) },
            { Operacion.ContrasenaInvalida,          new EventoConfig(Modulo.Error, Criticidad.Media) },
            { Operacion.MaximoIntentosLoginSuperado, new EventoConfig(Modulo.Error, Criticidad.Alta) },
            { Operacion.UsuarioBloqueado,              new EventoConfig(Modulo.Error, Criticidad.Alta) },
            { Operacion.UsuarioInactivo,             new EventoConfig(Modulo.Error, Criticidad.Media) },
            { Operacion.None,                     new EventoConfig(Modulo.None,  Criticidad.Baja) },
        };

        // Si una operación no está en el mapa, se usa un valor por defecto
        // para que un fallo de configuración nunca rompa el registro de la bitácora.
        private static readonly EventoConfig _porDefecto =
            new EventoConfig(Modulo.None, Criticidad.Media);

        public static EventoConfig Obtener(Operacion op)
        {
            return _map.TryGetValue(op, out EventoConfig cfg) ? cfg : _porDefecto;
        }

        public static Modulo ObtenerModulo(Operacion op) => Obtener(op).Modulo;
        public static Criticidad ObtenerCriticidad(Operacion op) => Obtener(op).Criticidad;
    }
}
