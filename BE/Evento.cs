using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Evento
    {
        /*public Evento(UsuarioBE pUser, Modulo pModulo, Operacion pOp)
        {
            Usuario = pUser;
            Fecha = DateTime.Now;
            Hora = DateTime.Now;
            Modulo = pModulo;
            Operacion = pOp;

            //Criticidad = EventConfigMap.ObtenerCriticidad(pOp);

            ModuloE = Modulo.ToString();
            OperacionE = Operacion.ToString();
        }*/

        // Nuevo constructor que permite texto libre para OperacionE
        /*public Evento(UsuarioBE pUser, Modulo pModulo, Operacion pOp, string errorOp)
        {
            Usuario = pUser;
            Fecha = DateTime.Now;
            Hora = DateTime.Now;
            Modulo = pModulo;
            Operacion = pOp;// Se intuye que sera Operacion.Error
            ModuloE = Modulo.ToString();
            OperacionE = errorOp; // Aquí guardamos el texto del error
        }*/
        //BORRAR EL RESTO Y DEJAR SOLO ESTE CONSTRUCTOR.
        /*public Evento(UsuarioBE usuario, Modulo modulo, Operacion operacion, Criticidad criticidad)
        {
            DateTime ahora = DateTime.Now;

            Usuario = usuario;
            Fecha = ahora;
            Hora = ahora;
            Modulo = modulo;
            Operacion = operacion;
            Criticidad = criticidad;

            ModuloE = modulo.ToString();
            OperacionE = operacion.ToString();
        }*/

        public Evento(UsuarioBE usuario, Modulo modulo, string operacion, Criticidad criticidad)
        {
            DateTime ahora = DateTime.Now;
            Usuario = usuario;
            Fecha = ahora;
            Hora = ahora;
            Modulo = modulo;
            ModuloE = modulo.ToString();
            Operacion = operacion;
            Criticidad = criticidad;
        }

        public int EventoId { get; set; }
        public UsuarioBE Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime Hora { get; set; }
        public Modulo Modulo { get; set; }
        public string ModuloE { get; set; }
        public string Operacion { get; set; }
        public string OperacionE { get; set; }//Operation Text
        public Criticidad Criticidad { get; set; }
    }
}
