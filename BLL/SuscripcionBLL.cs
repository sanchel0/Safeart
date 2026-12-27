using BE;
using BLL.Strategy;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class SuscripcionBLL
    {
        public const int PlanFree = 1;
        public const int PlanPro = 2;
        public const int PlanProPlus = 3;
        public const int DiasArrepentimiento = 10;
        public const string RolArtista = "Artista";

        private SuscripcionDAL suscripcionDAL = new SuscripcionDAL();
        private PlanSuscripcionDAL planDAL = new PlanSuscripcionDAL();
        private PagoDAL pagoDAL = new PagoDAL();
        private FacturaBLL facturaBLL = new FacturaBLL();
        private ReembolsoSuscripcionDAL reembolsoDAL = new ReembolsoSuscripcionDAL();

        public int GetPlanActualId()
        {
            ResumenSuscripcion r = GetResumen();
            if (!r.Vigente || !r.PlanSuscripcionId.HasValue) return PlanFree;
            return r.PlanSuscripcionId.Value;
        }

        public IPlanReglas GetReglasActuales()
        {
            return PlanReglasFactory.Crear(GetPlanActualId());
        }

        public static int LimiteServicios(int planId)
        {
            return PlanReglasFactory.Crear(planId).LimiteServicios;
        }

        public static bool PlanTieneReportes(int planId)
        {
            return PlanReglasFactory.Crear(planId).TieneReportes;
        }

        private static void ExigirArtista()
        {
            var rol = SessionManager.User.Rol;
            if (rol == null || rol.Nombre != RolArtista)
                throw new Exception("Solo los artistas pueden contratar una suscripción.");
        }

        // Suscripción paga que rige ahora (null = plan gratuito)
        public SuscripcionBE GetVigente()
        {
            ExigirArtista();
            return suscripcionDAL.GetVigente(SessionManager.User.ID, DateTime.Now);
        }

        public Dictionary<int, string> GetEstadosPorPago()
        {
            ExigirArtista();
            return suscripcionDAL.GetEstadosPorPago(SessionManager.User.ID);
        }

        public static bool PuedeArrepentirse(SuscripcionBE s)
        {
            return s.Estado == EstadoSuscripcion.Activa
                && DateTime.Now <= s.FechaInicio.AddDays(DiasArrepentimiento);
        }

        public ResumenSuscripcion GetResumen()
        {
            SuscripcionBE vigente = GetVigente();
            var r = new ResumenSuscripcion();

            if (vigente != null)
            {
                r.Vigente = true;
                r.Vence = vigente.FechaVencimiento;
                r.DiasRestantes = (int)Math.Ceiling((vigente.FechaVencimiento - DateTime.Now).TotalDays);
                r.PlanSuscripcionId = vigente.PlanSuscripcionId;
                r.NombrePlan = vigente.NombrePlan;
            }
            else
            {
                var planGratis = planDAL.GetAll().FirstOrDefault(p => p.PrecioMensual == 0 && p.Activo);
                r.Vigente = false;
                r.Vence = null;
                r.DiasRestantes = 0;
                r.PlanSuscripcionId = planGratis?.PlanSuscripcionId;
                r.NombrePlan = planGratis != null ? planGratis.Nombre : "Plan Gratuito";
            }
            return r;
        }

        private static void ExigirSinVigente(DateTime? ultimoVencimiento)
        {
            if (ultimoVencimiento.HasValue && ultimoVencimiento.Value > DateTime.Now)
                throw new Exception("Ya tenés una suscripción vigente. Podrás contratar otro plan cuando venza.");
        }

        public PlanSuscripcionBE GetPlanAContratar(int planId)
        {
            ExigirArtista();
            // Se valida ANTES de llamar a la pasarela
            ExigirSinVigente(suscripcionDAL.GetUltimoVencimiento(SessionManager.User.ID));

            PlanSuscripcionBE plan = planDAL.GetById(planId);
            if (plan == null || !plan.Activo)
                throw new Exception("El plan seleccionado ya no está disponible.");
            if (plan.PrecioMensual <= 0)
                throw new Exception("Este plan no requiere pago.");
            return plan;
        }

        public ResumenCobroBE GetResumenCobro(PlanSuscripcionBE plan)
        {
            facturaBLL.ObtenerDatosParaFacturar(SessionManager.User.ID);
            return FacturaBLL.CalcularCobro(plan.PrecioMensual);
        }

        public void CalcularVigencia(out DateTime inicio, out DateTime fin)
        {
            inicio = DateTime.Now;
            fin = inicio.AddMonths(1);
        }

        public int RegistrarPago(int planId, string medioPago, string estadoPasarela, decimal montoPasarela)
        {
            PlanSuscripcionBE plan = GetPlanAContratar(planId);
            ResumenCobroBE resumen = GetResumenCobro(plan);
            DatosFiscalesBE fiscal = facturaBLL.ObtenerDatosParaFacturar(SessionManager.User.ID);

            if (estadoPasarela != EstadoPago.Aprobado)
                throw new Exception("El pago fue rechazado por la pasarela. Verifique los datos o pruebe con otra tarjeta.");
            if (montoPasarela != resumen.Total)
                throw new Exception("El monto procesado no coincide con el precio del plan.");
            if (!PagoBLL.MedioValido(medioPago))
                throw new Exception("El medio de pago seleccionado no es válido.");

            int usuarioId = SessionManager.User.ID;
            DateTime ahora = DateTime.Now;
            int pagoId = 0, suscripcionId = 0, facturaId = 0;
            var vencidas = new List<int>();

            TransaccionDB.Ejecutar(tx =>
            {
                ExigirSinVigente(suscripcionDAL.GetUltimoVencimiento(usuarioId, tx));
                vencidas = suscripcionDAL.ExpirarVencidas(usuarioId, ahora, tx);

                pagoId = pagoDAL.InsertPago(usuarioId, resumen.Total, ahora, EstadoPago.Aprobado, medioPago, tx);

                DateTime fin = ahora.AddMonths(1);
                suscripcionId = suscripcionDAL.Insert(new SuscripcionBE
                {
                    PagoId = pagoId,
                    UsuarioId = usuarioId,
                    PlanSuscripcionId = plan.PlanSuscripcionId,
                    FechaInicio = ahora,
                    FechaVencimiento = fin,
                    PrecioContratado = plan.PrecioMensual,
                    Estado = EstadoSuscripcion.Activa
                }, tx);

                string detalle = TranslationService.Translate("Suscripción") + " " +
                    TranslationService.Translate(plan.Nombre) + " (" +
                    ahora.ToString("dd/MM/yyyy") + " " +
                    TranslationService.Translate("al") + " " +
                    fin.ToString("dd/MM/yyyy") + ")";

                facturaId = facturaBLL.Emitir(usuarioId, pagoId, null, suscripcionId, detalle, resumen, fiscal, ahora, tx);
            });

            EventoBLL.Insert(Operacion.PagarSuscripcion, null, EventoBLL.FormatearDetalleId(suscripcionId));

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(pagoId.ToString(), "Pago");
            dv.UpdateDV(suscripcionId.ToString(), "Suscripcion");
            dv.UpdateDV(facturaId.ToString(), "Factura");
            foreach (int id in vencidas) dv.UpdateDV(id.ToString(), "Suscripcion");
            return pagoId;
        }

        // Lo que hay que devolver: exactamente lo pagado. Valida ANTES de llamar a la pasarela.
        public decimal GetMontoReembolso(int suscripcionId)
        {
            SuscripcionBE s = GetVigente();
            if (s == null || s.SuscripcionId != suscripcionId || !PuedeArrepentirse(s))
                throw new Exception("La suscripción ya no admite arrepentimiento.");
            return reembolsoDAL.GetMontoPagado(s.PagoId);
        }

        public List<MovimientoFinancieroBE> GetReembolsos(DateTime? desde, DateTime? hasta)
        {
            ExigirArtista();
            return reembolsoDAL.GetByUsuario(SessionManager.User.ID)
                .Where(m => (!desde.HasValue || m.Fecha >= desde.Value.Date)
                         && (!hasta.HasValue || m.Fecha < hasta.Value.Date.AddDays(1)))
                .ToList();
        }

        // arrepentimiento = lo que el usuario vio y confirmó en el modal
        public void Cancelar(int suscripcionId, bool arrepentimiento)
        {
            SuscripcionBE s = GetVigente();
            if (s == null || s.SuscripcionId != suscripcionId || s.Estado != EstadoSuscripcion.Activa)
                throw new Exception("La suscripción ya no se puede cancelar.");
            if (PuedeArrepentirse(s) != arrepentimiento)
                throw new Exception("Las condiciones cambiaron. Volvé a abrir la cancelación.");

            string nuevo = arrepentimiento ? EstadoSuscripcion.Reembolsada : EstadoSuscripcion.Baja;

            int reembolsoId = 0;

            TransaccionDB.Ejecutar(tx =>
            {
                if (!suscripcionDAL.CambiarEstado(s.SuscripcionId, EstadoSuscripcion.Activa, nuevo, tx))
                    throw new Exception("La suscripción ya no se puede cancelar.");

                if (arrepentimiento)
                    reembolsoId = reembolsoDAL.Insert(s.SuscripcionId, DateTime.Now, tx);
            });

            EventoBLL.Insert(Operacion.CancelarSuscripcion, null, EventoBLL.FormatearDetalleId(s.SuscripcionId));

            var dv = new DigitoVerificadorBLL();
            dv.UpdateDV(s.SuscripcionId.ToString(), "Suscripcion");
            if (arrepentimiento)
                dv.UpdateDV(reembolsoId.ToString(), "ReembolsoSuscripcion");
        }
    }
}