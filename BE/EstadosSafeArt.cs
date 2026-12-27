namespace BE
{
    // Unico lugar donde viven los textos de estados/etapas/tipos.
    // En el codigo NUNCA se escribe "EnProgreso" a mano: se usa EstadoPedido.EnProgreso.
    // Si algun dia cambia un nombre, se cambia aca (y se migran los datos con un UPDATE).

    public static class EstadoPedido
    {
        public const string PendienteAceptacion = "PendienteAceptacion";
        public const string Rechazado = "Rechazado";
        public const string PendientePago = "PendientePago";
        public const string EnProgreso = "EnProgreso";
        public const string EnEvaluacion = "EnEvaluacion";
        public const string EnCorreccion = "EnCorreccion";
        public const string EnDisputa = "EnDisputa";
        public const string CerradoPorMediacion = "CerradoPorMediacion"; // resuelto por el admin: no se puede calificar
        public const string Finalizado = "Finalizado";
        public const string Cancelado = "Cancelado";

        // Pedidos con dinero retenido en Escrow y trabajo en curso
        public static readonly string[] Activos = { EnProgreso, EnEvaluacion, EnCorreccion };

        public static readonly string[] EnCurso = { PendienteAceptacion, PendientePago, EnProgreso, EnEvaluacion, EnCorreccion, EnDisputa };

        // Estados terminales: el pedido ya no cambia (solo lectura)
        public static readonly string[] Terminados = { Rechazado, Finalizado, Cancelado, CerradoPorMediacion };

        public static bool EsTerminado(string estado)
        {
            return System.Array.IndexOf(Terminados, estado) >= 0;
        }

        // Texto para mostrar en pantalla
        public static string Texto(string estado)
        {
            switch (estado)
            {
                case PendienteAceptacion: return "Pendiente de aceptación";
                case PendientePago: return "Pendiente de pago";
                case EnProgreso: return "En progreso";
                case EnEvaluacion: return "En evaluación";
                case EnCorreccion: return "En corrección";
                case EnDisputa: return "En disputa";
                case CerradoPorMediacion: return "Cerrado por mediación";
                default: return estado; // Rechazado, Finalizado, Cancelado
            }
        }

        // Todos los estados (para llenar filtros)
        public static readonly string[] Todos =
        {
            PendienteAceptacion, Rechazado, PendientePago, EnProgreso, EnEvaluacion,
            EnCorreccion, EnDisputa, Finalizado, Cancelado, CerradoPorMediacion
        };
    }

    public static class EtapaPedido
    {
        public const string PrimerEntregable = "PrimerEntregable";
        public const string Desarrollo = "Desarrollo";
        public const string EntregaFinal = "EntregaFinal";

        // Orden fijo de las etapas (igual para todos los pedidos)
        public static readonly string[] Orden = { PrimerEntregable, Desarrollo, EntregaFinal };

        public static string Texto(string etapa)
        {
            switch (etapa)
            {
                case PrimerEntregable: return "Primer entregable";
                case EntregaFinal: return "Entrega final";
                default: return etapa; // Desarrollo
            }
        }
    }

    public static class EstadoPago
    {
        public const string Aprobado = "Aprobado";
        public const string Rechazado = "Rechazado";
    }

    public static class EstadoSuscripcion
    {
        public const string Activa = "ACTIVA";
        public const string Vencida = "VENCIDA";
        public const string Baja = "BAJA";               // sigue con acceso hasta vencer
        public const string Reembolsada = "REEMBOLSADA"; // sin acceso
    }

    public static class EstadoEscrow
    {
        public const string Retenido = "Retenido";
        public const string Liberado = "Liberado";
        public const string Reembolsado = "Reembolsado";
        public const string Distribuido = "Distribuido";
    }

    public static class TipoTransaccion
    {
        public const string Liberacion = "Liberacion";   // parte del artista
        public const string Reembolso = "Reembolso";     // parte devuelta al cliente
        public const string Comision = "Comision";       // parte de SafeArt
    }

    public static class TipoMovimiento
    {
        public const string Ingreso = "Ingreso";
        public const string Retiro = "Retiro";
    }

    public static class TipoIntercambio
    {
        public const string Aceptacion = "Aceptacion";
        public const string Rechazo = "Rechazo";
        public const string Entregable = "Entregable";
        public const string SolicitudRevision = "SolicitudRevision";
        public const string Aprobacion = "Aprobacion";
        public const string Cancelacion = "Cancelacion";

        public static string Texto(string tipo)
        {
            switch (tipo)
            {
                case Aceptacion: return "Aceptó la solicitud";
                case Rechazo: return "Rechazó la solicitud";
                case Entregable: return "Presentó un entregable";
                case SolicitudRevision: return "Solicitó una revisión";
                case Aprobacion: return "Aprobó la etapa";
                case Cancelacion: return "Canceló el pedido";
                default: return tipo;
            }
        }
    }

}