namespace MiProyecto.Models
{
    public class Paciente
    {
        public int IdPAciente { get; set; }  
        public string TipoIdentificacion { get; set; }
        public string NumeroDocumento { get; set; }        
        public string Nombre  {get; set;}
        public string Apellido {get; set;}
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; }
        public string Genero { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; }   
    }
}
