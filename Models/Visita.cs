namespace MiProyecto.Models
{
    public class Visita
    {
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public DateTime FechaVisita { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
    }
}
