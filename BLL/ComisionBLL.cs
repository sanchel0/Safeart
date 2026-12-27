using BE;
using DAL;
using Services;
using System;

namespace BLL
{
    public class ComisionBLL
    {
        private ComisionDAL comisionDAL = new ComisionDAL();

        // Consulta la comisión activa actual para mostrarla o aplicarla en los cálculos
        public ComisionBE GetComisionActiva()
        {
            return comisionDAL.GetActiva();
        }

        // Modifica la comisión creando un nuevo registro histórico (patrón de versionado/histórico)
        public void ActualizarComision(decimal nuevoPorcentaje)
        {
            if (nuevoPorcentaje < 0 || nuevoPorcentaje > 100)
                throw new Exception("El porcentaje de comisión debe estar entre 0 y 100.");

            ComisionDAL comisionDAL = new ComisionDAL();

            // 1. Desactivamos las anteriores
            comisionDAL.DesactivarActuales(null);

            // 2. Insertamos la nueva comisión activa
            int nuevaComisionId = comisionDAL.Insert(nuevoPorcentaje, DateTime.Now);

            // 3. Auditoría y Dígito Verificador
            EventoBLL.Insert(Operacion.ModificarComision);
            //new DigitoVerificadorBLL().UpdateDV(nuevaComisionId.ToString(), "Comision");
            new DigitoVerificadorBLL().RecalculateTableDV("Comision");
        }
    }
}