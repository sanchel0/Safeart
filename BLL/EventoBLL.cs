using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class EventoBLL
    {
        private EventoDAL _eventoDAL;
        private static bool isTest = false;

        public static void Insert(Operacion operacion, string username = null, string detalle = null)
        {
            UsuarioBE usuario = !string.IsNullOrEmpty(username)
                ? new UsuarioBE(username)
                : SessionManager.User;

            if (usuario == null)
                throw new InvalidOperationException("Se debe indicar el username para registrar el evento.");

            EventoConfig cfg = EventConfigMap.Obtener(operacion);
            string texto = string.IsNullOrEmpty(detalle)
                ? operacion.ToString()
                : operacion + ": " + detalle;

            string id = new EventoDAL().Insert(new Evento(usuario, cfg.Modulo, texto, cfg.Criticidad));
            new DigitoVerificadorBLL().UpdateDV(id, "Eventos");
        }
        
        public static void Insert(Evento entity)
        {
            /*string id = new EventoDAL().Insert(entity);
            new DigitoVerificadorBLL().UpdateDV(id, "Eventos");*/
        }

        // Mueve a HistorialBitacora lo que supere 30 días y recalcula el DVV de Eventos
        public static void ArchivarAntiguos()
        {
            int movidos = new EventoDAL().ArchivarAntiguos();
            if (movidos > 0)
            {
                var dv = new DigitoVerificadorBLL();
                dv.UpdateDVVOnly("Eventos");
                dv.UpdateDVVOnly("HistorialBitacora");
            }
        }

        public List<string> GetOperaciones()
        {
            return new EventoDAL().GetOperaciones();
        }

        public List<string> GetModulos()
        {
            return new EventoDAL().GetModulos();
        }

        public List<Evento> GetEventosFiltrados(string username, DateTime? fechaInicio, DateTime? fechaFin,
                                        string modulo, string operacion, string criticidad)
        {
            _eventoDAL = new EventoDAL();
            return _eventoDAL.GetEventosFiltrados(username, fechaInicio, fechaFin, modulo, operacion, criticidad);
        }

        public void ValidarFechas(DateTime inicio, DateTime fin)
        {
            if (inicio > fin)
            {
                throw new Exception("La fecha de inicio no puede ser posterior a la fecha de fin.");
            }
        }

        // Recalcula DVH/DVV de la bitácora tras un cambio de username (el cascade ya actualizó las filas)
        public static void RecalcularDVPorCambioUsername(string nuevoUsername)
        {
            var dal = new EventoDAL();
            var dv = new DigitoVerificadorBLL();

            foreach (string tabla in new[] { "Eventos", "HistorialBitacora" })
            {
                List<int> ids = dal.GetIdsPorUsername(tabla, nuevoUsername);
                foreach (int id in ids)
                    dv.UpdateDV(id.ToString(), tabla);   // recalcula el DVH de la fila (+ DVV)
            }
        }

        public void ValidarParametros(Modulo? modulo, Operacion? operacion)
        {
            if (modulo == null || operacion == null)
            {
                throw new Exception("Existen campos obligatorios incompletos.");
            }
        }

        public static string FormatearDetalleId(int? id, string extra = null)
        {
            string idParte = (id.HasValue && id.Value > 0) ? $"ID {id.Value}" : null;
            string extraParte = !string.IsNullOrWhiteSpace(extra) ? extra.Trim() : null;

            if (idParte != null && extraParte != null)
                return $"{idParte}, {extraParte}";

            return idParte ?? extraParte;
        }
    }
}
