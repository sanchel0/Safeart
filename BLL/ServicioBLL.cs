using BE;
using BLL.Strategy;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class ServicioBLL
    {
        ServicioDAL servicioDAL;

        public ServicioBLL()
        {
            servicioDAL = new ServicioDAL();
        }

        public void Insert(ServicioBE pServicio)
        {
            Validar(pServicio);

            int artistaId = SessionManager.User.ID;

            // Límite según las reglas del plan vigente (Strategy)
            IPlanReglas reglas = new SuscripcionBLL().GetReglasActuales();
            int actuales = servicioDAL.ContarActivosByArtista(artistaId);

            if (actuales >= reglas.LimiteServicios)
                throw new Exception("Alcanzó el límite de servicios activos de su plan. Mejore su suscripción para publicar más.");

            /*int planId = new SuscripcionBLL().GetPlanActualId();
            int limite = SuscripcionBLL.LimiteServicios(planId);
            int actuales = servicioDAL.ContarActivosByArtista(artistaId);

            if (actuales >= limite)
                throw new Exception("Alcanzó el límite de servicios activos de su plan. Mejore su suscripción para publicar más.");*/

            pServicio.ArtistaId = artistaId;
            pServicio.FechaCreacion = DateTime.Now;
            pServicio.DVH = string.Empty;

            int nuevoId = servicioDAL.Insert(pServicio);
            pServicio.ServicioId = nuevoId;

            EventoBLL.Insert(Operacion.AltaServicio, null, EventoBLL.FormatearDetalleId(nuevoId));
            new DigitoVerificadorBLL().UpdateDV(nuevoId.ToString(), "Servicio");
        }

        public void Update(ServicioBE pServicio)
        {
            Validar(pServicio);
            VerificarPropiedad(pServicio.ServicioId);

            servicioDAL.Update(pServicio);

            EventoBLL.Insert(Operacion.ModificarServicio, null, EventoBLL.FormatearDetalleId(pServicio.ServicioId));
            new DigitoVerificadorBLL().UpdateDV(pServicio.ServicioId.ToString(), "Servicio");
        }

        public void Delete(int pId) // Baja lógica
        {
            var servicio = VerificarPropiedad(pId);

            if (!servicio.Activo)
                throw new Exception("El servicio ya se encuentra dado de baja.");

            bool tienePedidosEnCurso = new PedidoBLL().ExistePedidoEnCursoPorServicio(pId);
            if (tienePedidosEnCurso)
                throw new Exception("No puede dar de baja un servicio con pedidos activos o en curso.");

            servicioDAL.Delete(pId);

            EventoBLL.Insert(Operacion.BajaServicio, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "Servicio");
        }
        public void Activar(int pId) // Baja lógica
        {
            var servicio = VerificarPropiedad(pId);

            if (servicio.Activo)
                throw new Exception("El servicio ya se encuentra activado.");

            servicioDAL.Activar(pId);

            EventoBLL.Insert(Operacion.AltaServicio, null, EventoBLL.FormatearDetalleId(pId));
            new DigitoVerificadorBLL().UpdateDV(pId.ToString(), "Servicio");
        }
        public ServicioBE GetById(int pId)
        {
            return servicioDAL.GetById(pId);
        }

        public List<ServicioBE> GetByArtista(int pArtistaId)
        {
            return servicioDAL.GetByArtista(pArtistaId);
        }

        // ===== Consultas publicas (lado Cliente) =====

        public List<ServicioBE> Buscar(string texto, string categoria, decimal? precioMin, decimal? precioMax)
        {
            if ((precioMin.HasValue && precioMin.Value < 0) ||
                (precioMax.HasValue && precioMax.Value < 0) ||
                (precioMin.HasValue && precioMax.HasValue && precioMin.Value > precioMax.Value))
                throw new Exception("Los criterios ingresados contienen información inválida o incompleta.");

            return servicioDAL.Buscar(texto, categoria, precioMin, precioMax);
        }

        public ServicioBE GetDetalle(int pId)
        {
            return servicioDAL.GetDetalleById(pId);
        }

        public List<ServicioBE> GetActivosByArtista(int pArtistaId)
        {
            return servicioDAL.GetActivosByArtista(pArtistaId);
        }

        // Valida que el servicio exista y pertenezca al usuario logueado
        private ServicioBE VerificarPropiedad(int pId)
        {
            var existente = servicioDAL.GetById(pId);

            if (existente == null || existente.ArtistaId != SessionManager.User.ID)
                throw new Exception("El servicio no existe o no le pertenece.");

            return existente;
        }

        private void Validar(ServicioBE s)
        {
            s.Titulo = s.Titulo?.Trim();
            s.Descripcion = s.Descripcion?.Trim();

            if (string.IsNullOrWhiteSpace(s.Titulo) ||
                string.IsNullOrWhiteSpace(s.Categoria) ||
                string.IsNullOrWhiteSpace(s.Descripcion))
                throw new Exception("Existen campos obligatorios vacíos.");

            if (s.Descripcion.Length > 500 || s.Titulo.Length > 100)
                throw new Exception("Algún campo supera la longitud máxima permitida.");

            if (!TieneLetras(s.Titulo))
                throw new Exception("El título debe contener letras.");

            if (!TieneLetras(s.Descripcion))
                throw new Exception("La descripción debe contener letras.");

            if (s.PrecioBase <= 0)
                throw new Exception("El precio base debe ser mayor a cero.");

            if (s.TiempoEstimadoDias.HasValue && s.TiempoEstimadoDias.Value <= 0)
                throw new Exception("El tiempo estimado debe ser mayor a cero.");
        }

        private static bool TieneLetras(string texto)
        {
            return texto.Any(char.IsLetter);
        }
    }
}
