using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;

namespace BLL
{
    public class PlanSuscripcionBLL
    {
        PlanSuscripcionDAL planDAL;

        public PlanSuscripcionBLL()
        {
            planDAL = new PlanSuscripcionDAL();
        }

        public void Insert(PlanSuscripcionBE pPlan)
        {
            Validar(pPlan);

            if (planDAL.ExisteNombre(pPlan.Nombre, 0))
                throw new Exception("Ya existe un plan de suscripción con ese nombre.");

            pPlan.Activo = true;            // un plan nuevo siempre nace activo
            pPlan.DVH = string.Empty;       // placeholder: DVH es NOT NULL, lo recalcula UpdateDV

            int nuevoId = planDAL.Insert(pPlan);
            pPlan.PlanSuscripcionId = nuevoId;

            EventoBLL.Insert(Operacion.CrearPlan, null, EventoBLL.FormatearDetalleId(nuevoId));
            new DigitoVerificadorBLL().UpdateDV(nuevoId.ToString(), "PlanSuscripcion");
        }

        public void Update(PlanSuscripcionBE pPlan)
        {
            Validar(pPlan);

            if (planDAL.GetById(pPlan.PlanSuscripcionId) == null)
                throw new Exception("El plan de suscripción no existe.");

            /*if (planDAL.ExisteNombre(pPlan.Nombre, pPlan.PlanSuscripcionId))
                throw new Exception("Ya existe un plan de suscripción con ese nombre.");*/

            // Las suscripciones ya contratadas no se ven afectadas: guardan PrecioContratado
            planDAL.Update(pPlan);

            EventoBLL.Insert(Operacion.ModificarPlan, null, EventoBLL.FormatearDetalleId(pPlan.PlanSuscripcionId));
            new DigitoVerificadorBLL().UpdateDV(pPlan.PlanSuscripcionId.ToString(), "PlanSuscripcion");
        }

        // Baja logica: bloquea nuevas contrataciones. No toca las suscripciones vigentes.
        public void Desactivar(int pId)
        {
            var plan = planDAL.GetById(pId);

            if (plan == null)
                throw new Exception("El plan de suscripción no existe.");

            if (!plan.Activo)
                throw new Exception("El plan de suscripción ya se encuentra desactivado.");

            // Protegido: siempre debe quedar al menos un plan para que los artistas puedan elegir
            if (planDAL.ContarActivos() <= 1)
                throw new Exception("El plan seleccionado se encuentra protegido por el sistema (es el único plan activo) y no puede desactivarse.");

            planDAL.Desactivar(pId);

            EventoBLL.Insert(Operacion.DesactivarPlan, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "PlanSuscripcion");
        }

        public void Activar(int pId)
        {
            var plan = planDAL.GetById(pId);

            if (plan == null)
                throw new Exception("El plan de suscripción no existe.");

            if (plan.Activo)
                throw new Exception("El plan de suscripción ya se encuentra activado.");

            planDAL.Activar(pId);

            EventoBLL.Insert(Operacion.ActivarPlan, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "PlanSuscripcion");
        }

        public PlanSuscripcionBE GetById(int pId)
        {
            return planDAL.GetById(pId);
        }

        public List<PlanSuscripcionBE> GetAll()
        {
            return planDAL.GetAll();
        }

        // Para el lado Artista: solo planes contratables
        public List<PlanSuscripcionBE> GetActivos()
        {
            return planDAL.GetActivos();
        }

        private void Validar(PlanSuscripcionBE p)
        {
            if (EsPlanGratuito(p))
            {
                if (p.PrecioMensual != 0m)
                    throw new Exception("El plan gratuito siempre debe tener precio cero.");
                return;
            }

            if (p.PrecioMensual <= 0)
                throw new Exception("El precio mensual debe ser mayor a cero.");
        }

        private bool EsPlanGratuito(PlanSuscripcionBE plan)
        {
            if (plan == null) return false;
            return string.Equals(plan.Nombre?.Trim(), "Plan Basic", StringComparison.OrdinalIgnoreCase);
        }
    }
}
