using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Strategy
{
    public interface IPlanReglas
    {
        string Nombre { get; }
        int LimiteServicios { get; }
        bool TieneReportes { get; }
    }

    public class PlanFreeReglas : IPlanReglas
    {
        public string Nombre { get { return "Free"; } }
        public int LimiteServicios { get { return 4; } }
        public bool TieneReportes { get { return false; } }
    }

    public class PlanProReglas : IPlanReglas
    {
        public string Nombre { get { return "Pro"; } }
        public int LimiteServicios { get { return 10; } }
        public bool TieneReportes { get { return true; } }
    }

    public class PlanProPlusReglas : IPlanReglas
    {
        public string Nombre { get { return "Pro Plus"; } }
        public int LimiteServicios { get { return 20; } }
        public bool TieneReportes { get { return true; } }
    }
}
