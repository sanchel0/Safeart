using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class PedidoBLL
    {
        public const int MaxRevisionesPorEtapa = 3;

        PedidoDAL pedidoDAL;
        IntercambioDAL intercambioDAL;
        DisputaDAL disputaDAL;
        ServicioBLL servicioBLL;
        EscrowBLL escrowBLL;

        public PedidoBLL()
        {
            pedidoDAL = new PedidoDAL();
            intercambioDAL = new IntercambioDAL();
            disputaDAL = new DisputaDAL();
            servicioBLL = new ServicioBLL();
            escrowBLL = new EscrowBLL();
        }

        // ================= SOLICITAR (Cliente) =================

        public int Solicitar(int pServicioId, string pDescripcion)
        {
            if (string.IsNullOrWhiteSpace(pDescripcion))
                throw new Exception("Existen campos obligatorios vacíos.");

            if (pDescripcion.Trim().Length > 1000)
                throw new Exception("La descripción supera la longitud máxima permitida (1000 caracteres).");

            ServicioBE servicio = servicioBLL.GetDetalle(pServicioId);
            if (servicio == null)
                throw new Exception("El servicio seleccionado ya no está disponible.");

            int usuarioId = SessionManager.User.ID;

            if (servicio.ArtistaId == usuarioId)
                throw new Exception("No puede contratar su propio servicio.");

            var pedido = new PedidoBE
            {
                ServicioId = servicio.ServicioId,
                ClienteId = usuarioId,
                ArtistaId = servicio.ArtistaId,
                FechaCreacion = DateTime.Now,
                Descripcion = pDescripcion.Trim(),
                Etapa = EtapaPedido.PrimerEntregable,
                Estado = EstadoPedido.PendienteAceptacion,
                MontoTotal = servicio.PrecioBase,
                DVH = string.Empty
            };

            int nuevoId = pedidoDAL.Insert(pedido);

            EventoBLL.Insert(Operacion.SolicitarPedido, null, EventoBLL.FormatearDetalleId(nuevoId));
            new DigitoVerificadorBLL().UpdateDV(nuevoId.ToString(), "Pedido");

            return nuevoId;
        }

        // ================= CONSULTAS =================

        public bool ExistePedidoEnCursoPorServicio(int servicioId)
        {
            return new PedidoDAL().ExistePedidoEnCursoPorServicio(servicioId);
        }

        public List<PedidoBE> GetMisPedidos(string pVista, DateTime? pDesde, DateTime? pHasta, int pPagina, int pTamano, out int total)
        {
            try
            {
                if (pDesde.HasValue && pHasta.HasValue && pDesde.Value > pHasta.Value)
                    throw new Exception("La fecha 'Desde' no puede ser posterior a 'Hasta'.");

                return pedidoDAL.GetPaginado(SessionManager.User.ID, pVista, pDesde, pHasta, pPagina, pTamano, out total);
            }
            catch (Exception ex) { throw new Exception(ex.Message); }
        }

        // Solo devuelve el pedido si el usuario logueado es su cliente o su artista
        public PedidoBE GetDetalle(int pPedidoId)
        {
            PedidoBE pedido = pedidoDAL.GetById(pPedidoId);
            if (pedido == null) return null;

            int usuarioId = SessionManager.User.ID;
            if (pedido.ClienteId != usuarioId && pedido.ArtistaId != usuarioId)
                return null;

            return pedido;
        }

        // Historial cronológico del pedido (solo si es parte del pedido)
        public List<IntercambioBE> GetHistorial(int pPedidoId)
        {
            if (GetDetalle(pPedidoId) == null)
                throw new Exception("El pedido no existe o no le pertenece.");

            return intercambioDAL.GetByPedido(pPedidoId);
        }

        // null si el pedido no tuvo disputa
        public DisputaBE GetDisputa(int pPedidoId)
        {
            if (GetDetalle(pPedidoId) == null)
                throw new Exception("El pedido no existe o no le pertenece.");

            return disputaDAL.GetByPedido(pPedidoId);
        }

        // ================= REGLAS: QUE PUEDE HACER CADA USUARIO =================

        // Unico lugar donde se decide "quien puede hacer que en cada estado".
        // Los estados terminales son SOLO LECTURA: ninguna bandera en true.
        public AccionesPedido AccionesDisponibles(PedidoBE pPedido)
        {
            int usuarioId = SessionManager.User.ID;
            bool esCliente = pPedido.ClienteId == usuarioId;
            bool esArtista = pPedido.ArtistaId == usuarioId;

            var a = new AccionesPedido();

            if (EstadoPedido.EsTerminado(pPedido.Estado))
            {
                a.EsSoloLectura = true;
                a.PuedeCalificar = esCliente && pPedido.Estado == EstadoPedido.Finalizado && !pPedido.Calificacion.HasValue;
                return a;
            }

            bool ultimaEtapa = pPedido.Etapa == EtapaPedido.EntregaFinal;

            switch (pPedido.Estado)
            {
                case EstadoPedido.PendienteAceptacion:
                    a.PuedeAceptar = esArtista;
                    a.PuedeRechazar = esArtista;
                    if (esCliente) a.MensajeEspera = "Esperando la respuesta del artista.";
                    break;

                case EstadoPedido.PendientePago:
                    a.PuedePagar = esCliente;
                    if (esArtista) a.MensajeEspera = "Esperando el pago del cliente.";
                    break;

                case EstadoPedido.EnProgreso:
                    a.PuedeEntregar = esArtista;
                    if (esCliente) a.MensajeEspera = "El artista está trabajando en el pedido.";
                    break;

                case EstadoPedido.EnEvaluacion:
                    a.PuedeAprobar = esCliente && !ultimaEtapa;
                    a.PuedeFinalizar = esCliente && ultimaEtapa;
                    a.PuedeSolicitarRevision = esCliente;
                    if (esArtista) a.MensajeEspera = "Esperando la evaluación del cliente.";
                    break;

                case EstadoPedido.EnCorreccion:
                    a.PuedeEntregar = esArtista;
                    if (esCliente) a.MensajeEspera = "El artista está realizando las correcciones solicitadas.";
                    break;

                case EstadoPedido.EnDisputa:
                    a.MensajeEspera = "Pedido en disputa: un administrador debe resolverla.";
                    break;
            }

            bool conTrabajoEnCurso = EstadoPedido.Activos.Contains(pPedido.Estado);

            // Cancelar: solo el cliente. Con trabajo en curso (antes de EntregaFinal)
            // o en PendientePago (no hay dinero retenido).
            a.PuedeCancelar = esCliente && !ultimaEtapa &&
                              (conTrabajoEnCurso || pPedido.Estado == EstadoPedido.PendientePago);

            // Disputa: cualquiera de las dos partes mientras haya trabajo en curso
            a.PuedeAbrirDisputa = (esCliente || esArtista) && conTrabajoEnCurso;

            // Calificar: solo el cliente, si el pedido está finalizado y aún no fue calificado
            a.PuedeCalificar = esCliente && pPedido.Estado == EstadoPedido.Finalizado && !pPedido.Calificacion.HasValue;

            return a;
        }

        public void Calificar(int pPedidoId, int pEstrellas)
        {
            if (pEstrellas < 1 || pEstrellas > 5)
                throw new Exception("La calificación debe estar entre 1 y 5.");

            PedidoBE p = GetDetalle(pPedidoId);
            if (p == null || p.ClienteId != SessionManager.User.ID)
                throw new Exception("El pedido no existe o no le pertenece.");

            if (p.Estado != EstadoPedido.Finalizado || p.Calificacion != null)
                throw new Exception("El pedido no admite calificación.");

            if (!pedidoDAL.Calificar(p.PedidoId, pEstrellas))
                throw new Exception("No se pudo registrar la calificación.");

            EventoBLL.Insert(Operacion.CalificarPedido, null, EventoBLL.FormatearDetalleId(p.PedidoId));
            new DigitoVerificadorBLL().UpdateDV(p.PedidoId.ToString(), "Pedido");
        }

        // ================= ACCIONES =================

        // Carga el pedido y valida pertenencia, estado no terminal y permiso
        private PedidoBE ObtenerParaAccion(int pPedidoId, Func<AccionesPedido, bool> permitida, string mensaje)
        {
            PedidoBE pedido = GetDetalle(pPedidoId);
            if (pedido == null)
                throw new Exception("El pedido no existe o no le pertenece.");

            if (EstadoPedido.EsTerminado(pedido.Estado))
                throw new Exception("El pedido está cerrado y no admite cambios.");

            if (!permitida(AccionesDisponibles(pedido)))
                throw new Exception(mensaje);

            return pedido;
        }

        // Cambia el estado (UPDATE condicional) y deja la fila del historial, todo en una transacción
        private void Transicion(PedidoBE p, string estadoNuevo, string tipo, string comentario,
                                List<ArchivoBE> archivos, string etapaNueva, Operacion operacion,
                                Action<TransaccionDB> extra = null, Action despuesDelCommit = null)
        {
            var intercambio = new IntercambioBE
            {
                PedidoId = p.PedidoId,
                UsuarioId = SessionManager.User.ID,
                Etapa = p.Etapa,
                Tipo = tipo,
                Comentario = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim(),
                Fecha = DateTime.Now,
                DVH = string.Empty
            };

            archivos = archivos ?? new List<ArchivoBE>();

            TransaccionDB.Ejecutar(tx =>
            {
                if (!pedidoDAL.CambiarEstado(p.PedidoId, p.Estado, estadoNuevo, tx))
                    throw new Exception("El pedido cambió de estado. Actualice la página.");

                if (etapaNueva != null)
                    pedidoDAL.ActualizarEtapa(p.PedidoId, etapaNueva, tx);

                intercambio.IntercambioArchivoId = intercambioDAL.Insert(intercambio, tx);

                foreach (var archivo in archivos)
                {
                    archivo.IntercambioArchivoId = intercambio.IntercambioArchivoId;
                    archivo.ArchivoId = intercambioDAL.InsertArchivo(archivo, tx);
                }

                if (extra != null) extra(tx);
            });

            EventoBLL.Insert(operacion, null, EventoBLL.FormatearDetalleId(p.PedidoId));

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(p.PedidoId.ToString(), "Pedido");
            dv.UpdateDV(intercambio.IntercambioArchivoId.ToString(), "IntercambioArchivo");
            foreach (var archivo in archivos)
                dv.UpdateDV(archivo.ArchivoId.ToString(), "Archivo");

            if (despuesDelCommit != null) despuesDelCommit();
        }

        public void Aceptar(int pPedidoId)
        {
            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeAceptar, "No puede aceptar este pedido.");
            Transicion(p, EstadoPedido.PendientePago, TipoIntercambio.Aceptacion, null, null, null, Operacion.AceptarPedido);
        }

        public void Rechazar(int pPedidoId, string pMotivo)
        {
            if (pMotivo != null && pMotivo.Trim().Length > 1000)
                throw new Exception("El motivo supera la longitud máxima permitida (1000 caracteres).");

            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeRechazar, "No puede rechazar este pedido.");
            Transicion(p, EstadoPedido.Rechazado, TipoIntercambio.Rechazo, pMotivo, null, null, Operacion.RechazarPedido);
        }

        // Artista: entrega con al menos un archivo (ERR041)
        public void Entregar(int pPedidoId, string pComentario, List<ArchivoBE> pArchivos)
        {
            if (pArchivos == null || pArchivos.Count == 0)
                throw new Exception("Debe adjuntar al menos un archivo.");

            if (pComentario != null && pComentario.Trim().Length > 1000)
                throw new Exception("El comentario supera la longitud máxima permitida (1000 caracteres).");

            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeEntregar, "No puede presentar un avance en este pedido.");
            Transicion(p, EstadoPedido.EnEvaluacion, TipoIntercambio.Entregable, pComentario, pArchivos, null, Operacion.PresentarAvance);
        }

        // Cliente: comentario obligatorio, archivos opcionales (ERR041, ERR024)
        public void SolicitarRevision(int pPedidoId, string pComentario, List<ArchivoBE> pArchivos)
        {
            if (string.IsNullOrWhiteSpace(pComentario))
                throw new Exception("Debe detallar las correcciones solicitadas.");

            if (pComentario.Trim().Length > 1000)
                throw new Exception("El comentario supera la longitud máxima permitida (1000 caracteres).");

            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeSolicitarRevision, "No puede solicitar una revisión en este pedido.");

            if (intercambioDAL.ContarRevisiones(p.PedidoId, p.Etapa, TipoIntercambio.SolicitudRevision) >= MaxRevisionesPorEtapa)
                throw new Exception("Se alcanzó el límite de revisiones permitidas para esta etapa.");

            Transicion(p, EstadoPedido.EnCorreccion, TipoIntercambio.SolicitudRevision, pComentario, pArchivos, null, Operacion.SolicitarRevision);
        }

        // Cliente: aprueba una etapa intermedia. Sin archivos ni comentario.
        public void AprobarEtapa(int pPedidoId)
        {
            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeAprobar, "No puede aprobar la etapa de este pedido.");

            int idx = Array.IndexOf(EtapaPedido.Orden, p.Etapa);
            if (idx < 0 || idx >= EtapaPedido.Orden.Length - 1)
                throw new Exception("La etapa actual no admite aprobación intermedia.");

            Transicion(p, EstadoPedido.EnProgreso, TipoIntercambio.Aprobacion, null, null, EtapaPedido.Orden[idx + 1], Operacion.AprobarEtapa);
        }

        // Cliente. Sin pago todavía: solo cambia el estado. Con fondos: reparte según la etapa.
        public void Cancelar(int pPedidoId, string pMotivo)
        {
            if (pMotivo != null && pMotivo.Trim().Length > 1000)
                throw new Exception("El motivo supera la longitud máxima permitida (1000 caracteres).");

            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeCancelar, "No puede cancelar este pedido.");

            if (p.Estado == EstadoPedido.PendientePago)
            {
                Transicion(p, EstadoPedido.Cancelado, TipoIntercambio.Cancelacion, pMotivo, null, null, Operacion.CancelarPedido);
                return;
            }

            // PrimerEntregable: 100% al cliente. Más adelante: 50% / 50% (la comisión sale de la parte del artista)
            decimal pctCliente = p.Etapa == EtapaPedido.PrimerEntregable ? 100m : 50m;
            PlanDistribucion plan = escrowBLL.Planificar(p.PedidoId, pctCliente);

            Transicion(p, EstadoPedido.Cancelado, TipoIntercambio.Cancelacion, pMotivo, null, null, Operacion.CancelarPedido,
                tx => escrowBLL.Aplicar(plan, tx),
                () => escrowBLL.ActualizarDV(plan));
        }

        // Cliente aprueba la etapa final: el 100% va al artista menos la comisión
        public void Finalizar(int pPedidoId)
        {
            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeFinalizar, "No puede finalizar este pedido.");

            PlanDistribucion plan = escrowBLL.Planificar(p.PedidoId, 0m);

            Transicion(p, EstadoPedido.Finalizado, TipoIntercambio.Aprobacion, null, null, null, Operacion.AprobarEtapa,
                tx => escrowBLL.Aplicar(plan, tx),
                () => escrowBLL.ActualizarDV(plan));
        }

        // Cualquiera de las partes: congela el pedido y crea la disputa
        public void AbrirDisputa(int pPedidoId, string pMotivo)
        {
            if (string.IsNullOrWhiteSpace(pMotivo))
                throw new Exception("Debe indicar el motivo de la disputa.");

            if (pMotivo.Trim().Length > 1000)
                throw new Exception("El motivo supera la longitud máxima permitida (1000 caracteres).");

            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeAbrirDisputa, "No puede abrir una disputa en este pedido.");

            var disputa = new DisputaBE
            {
                PedidoId = p.PedidoId,
                UsuarioId = SessionManager.User.ID,
                Descripcion = pMotivo.Trim(),
                FechaApertura = DateTime.Now,
                DVH = string.Empty
            };

            TransaccionDB.Ejecutar(tx =>
            {
                if (!pedidoDAL.CambiarEstado(p.PedidoId, p.Estado, EstadoPedido.EnDisputa, tx))
                    throw new Exception("El pedido cambió de estado. Actualice la página.");

                disputa.DisputaId = disputaDAL.Insert(disputa, tx);
            });

            EventoBLL.Insert(Operacion.AbrirDisputa, null, EventoBLL.FormatearDetalleId(p.PedidoId));

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(p.PedidoId.ToString(), "Pedido");
            dv.UpdateDV(disputa.DisputaId.ToString(), "Disputa");
        }

        // Administrador. La pantalla debe protegerse con una patente de admin.
        // pPctCliente = % del dinero retenido que se reembolsa al cliente; el resto es del artista (menos comisión).
        public void ResolverDisputa(int pPedidoId, decimal pPctCliente, string pResolucion)
        {
            if (string.IsNullOrWhiteSpace(pResolucion))
                throw new Exception("Debe escribir la resolución.");

            if (pResolucion.Trim().Length > 1000)
                throw new Exception("La resolución supera la longitud máxima permitida (1000 caracteres).");

            if (pPctCliente < 0 || pPctCliente > 100)
                throw new Exception("El porcentaje debe estar entre 0 y 100.");

            PedidoBE p = pedidoDAL.GetById(pPedidoId);
            if (p == null || p.Estado != EstadoPedido.EnDisputa)
                throw new Exception("El pedido no está en disputa.");

            DisputaBE disputa = disputaDAL.GetByPedido(pPedidoId);
            if (disputa == null || disputa.Resuelta)
                throw new Exception("La disputa no existe o ya fue resuelta.");

            PlanDistribucion plan = escrowBLL.Planificar(p.PedidoId, pPctCliente);

            TransaccionDB.Ejecutar(tx =>
            {
                if (!pedidoDAL.CambiarEstado(p.PedidoId, EstadoPedido.EnDisputa, EstadoPedido.CerradoPorMediacion, tx))
                    throw new Exception("El pedido cambió de estado. Actualice la página.");

                disputaDAL.Resolver(disputa.DisputaId, pResolucion.Trim(), pPctCliente, SessionManager.User.ID, DateTime.Now, tx);
                escrowBLL.Aplicar(plan, tx);
            });

            EventoBLL.Insert(Operacion.ResolverDisputa, null, EventoBLL.FormatearDetalleId(p.PedidoId));

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(p.PedidoId.ToString(), "Pedido");
            dv.UpdateDV(disputa.DisputaId.ToString(), "Disputa");
            escrowBLL.ActualizarDV(plan);
        }

        // null si no hay dinero retenido (cancelación en PendientePago)
        public PlanDistribucion PlanCancelacion(int pPedidoId)
        {
            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeCancelar, "No puede cancelar este pedido.");
            if (p.Estado == EstadoPedido.PendientePago) return null;

            decimal pctCliente = p.Etapa == EtapaPedido.PrimerEntregable ? 100m : 50m;
            return escrowBLL.Planificar(p.PedidoId, pctCliente);
        }

        public PlanDistribucion PlanFinalizacion(int pPedidoId)
        {
            var p = ObtenerParaAccion(pPedidoId, a => a.PuedeFinalizar, "No puede finalizar este pedido.");
            return escrowBLL.Planificar(p.PedidoId, 0m);
        }

        public bool ExistePedidoEnCursoPorUsuario(int usuarioId)
        {
            return new PedidoDAL().ExistePedidoEnCursoPorUsuario(usuarioId);
        }
    }
}