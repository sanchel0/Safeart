using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class AccionesPedido
    {
        public bool PuedeAceptar { get; set; }
        public bool PuedeRechazar { get; set; }
        public bool PuedePagar { get; set; }
        public bool PuedeEntregar { get; set; }
        public bool PuedeAprobar { get; set; }            // etapa intermedia
        public bool PuedeFinalizar { get; set; }          // etapa EntregaFinal
        public bool PuedeSolicitarRevision { get; set; }
        public bool PuedeCancelar { get; set; }
        public bool PuedeAbrirDisputa { get; set; }
        public bool PuedeCalificar { get; set; }

        // Pedido en estado terminal: ningún botón de acción
        public bool EsSoloLectura { get; set; }

        // Texto cuando el que tiene que actuar es la otra parte
        public string MensajeEspera { get; set; }

        public bool PuedeEvaluar
        {
            get { return PuedeAprobar || PuedeFinalizar || PuedeSolicitarRevision; }
        }

        // El pedido está esperando algo de ESTE usuario (marca "Requiere tu acción")
        public bool RequiereMiAccion
        {
            get { return PuedeAceptar || PuedePagar || PuedeEntregar || PuedeEvaluar; }
        }
    }
}
