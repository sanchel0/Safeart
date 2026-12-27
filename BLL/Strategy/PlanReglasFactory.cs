using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Strategy
{
    public static class PlanReglasFactory
    {
        public static IPlanReglas Crear(int planId)
        {
            switch (planId)
            {
                case SuscripcionBLL.PlanProPlus: return new PlanProPlusReglas();
                case SuscripcionBLL.PlanPro: return new PlanProReglas();
                default: return new PlanFreeReglas();   // Free o desconocido
            }
        }
    }
}
