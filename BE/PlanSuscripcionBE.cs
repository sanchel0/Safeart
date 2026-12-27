namespace BE
{
    public class PlanSuscripcionBE
    {
        public PlanSuscripcionBE()
        {
            Activo = true;
        }

        public int PlanSuscripcionId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }   // NULL en la base de datos
        public decimal PrecioMensual { get; set; }
        public bool Activo { get; set; }          // 0 = no disponible para nuevas contrataciones
        public string DVH { get; set; }
    }
}
