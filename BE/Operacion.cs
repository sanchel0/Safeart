using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public enum Operacion
    {
        BaseDatosEliminada,

        InconsistenciaDigitosVerificadores,
        InconsistenciaUsuario,
        InconsistenciaPermisos,
        InconsistenciaPermisosPermisos,
        InconsistenciaEventos,
        InconsistenciaHistorialBitacora,
        InconsistenciaSuscripcion,
        InconsistenciaDisputa,
        InconsistenciaPlanSuscripcion,
        InconsistenciaEscrow,
        InconsistenciaTransaccion,
        InconsistenciaPedido,
        InconsistenciaComision,
        InconsistenciaPago,
        InconsistenciaDatosFiscales,
        InconsistenciaFactura,
        InconsistenciaObra,
        InconsistenciaIntercambioArchivo,
        InconsistenciaServicio,
        InconsistenciaArchivo,
        
        Login,
        Logout,
        CambiarClave,
        CambiarIdioma,
        RegistrarUsuario,
        ModificarUsuario,
        DesactivarUsuario,
        BloquearUsuario,
        DesbloquearUsuario,
        ActivarUsuario,
        Backup,
        Restore,
        RecalcularDVs,

        AltaServicio,
        ModificarServicio,
        BajaServicio,

        CargarObra,
        ModificarObra,
        EliminarObra,
        DarDeBajaObra,
        ReactivarObra,

        CrearPlan,
        ModificarPlan,
        DesactivarPlan,

        SolicitarPedido,
        CalificarPedido,
        AceptarPedido,
        RechazarPedido,
        PresentarAvance,
        SolicitarRevision,
        AprobarEtapa,
        CancelarPedido,
        AbrirDisputa,

        PagarSuscripcion,
        CancelarSuscripcion,

        PagoRechazado,
        PagarPedido,
        ModificarComision,
        ResolverDisputa,

        CrearPermiso,
        ModificarPermiso,
        EliminarPermiso,

        RegistrarRol,
        ModificarRol,
        EliminarRol,

        RegistrarFamilia,
        ModificarFamilia,
        EliminarFamilia,

        RegistrarTransaccion,
        ActivarPlan,
        SolicitarRecuperacionPassword,
        EnviarComprobante,
        //ERRORS

        AccesoDenegado,
        Error,
        None,
        SesionYaIniciada,
        ContrasenaInvalida,
        MaximoIntentosLoginSuperado,
        UsuarioBloqueado,
        UsuarioInactivo

    }
}
