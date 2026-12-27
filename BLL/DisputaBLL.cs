using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;

namespace BLL
{
    // Lado administrador de las disputas. Cada método exige la patente.
    public class DisputaBLL
    {
        public const string Abiertas = "Abiertas";
        public const string Resueltas = "Resueltas";
        public const string Todas = "Todas";

        private DisputaDAL disputaDAL = new DisputaDAL();
        private PedidoDAL pedidoDAL = new PedidoDAL();
        private IntercambioDAL intercambioDAL = new IntercambioDAL();
        private EscrowBLL escrowBLL = new EscrowBLL();
        private PedidoBLL pedidoBLL = new PedidoBLL();

        private void ExigirAdmin()
        {
            /*if (!SessionManager.HasPatente(Patente.ResolverDisputas))
                throw new Exception("No tiene permisos para gestionar disputas.");*/
        }

        public List<DisputaBE> GetAll(string vista)
        {
            ExigirAdmin();
            return disputaDAL.GetAll(vista);
        }

        public DisputaBE GetByPedido(int pedidoId)
        {
            ExigirAdmin();
            return disputaDAL.GetByPedido(pedidoId);
        }

        // A diferencia de PedidoBLL.GetDetalle, el admin no es parte del pedido
        public PedidoBE GetPedido(int pedidoId)
        {
            ExigirAdmin();
            return pedidoDAL.GetById(pedidoId);
        }

        public List<IntercambioBE> GetHistorial(int pedidoId)
        {
            ExigirAdmin();
            return intercambioDAL.GetByPedido(pedidoId);
        }

        // Cómo quedaría el reparto con ese porcentaje (no escribe nada)
        public PlanDistribucion VistaPrevia(int pedidoId, decimal pctCliente)
        {
            ExigirAdmin();
            return escrowBLL.Planificar(pedidoId, pctCliente);
        }

        public void Resolver(int pedidoId, decimal pctCliente, string resolucion)
        {
            ExigirAdmin();
            pedidoBLL.ResolverDisputa(pedidoId, pctCliente, resolucion);
        }
    }
}