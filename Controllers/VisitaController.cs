using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiProyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitaController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public VisitaController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("registrar")]
        public IActionResult RegistrarVisita([FromBody] Visita visita)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_RegistrarVisita", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PacienteId", visita.PacienteId);
                    cmd.Parameters.AddWithValue("@MedicoId", visita.MedicoId);
                    cmd.Parameters.AddWithValue("@FechaVisita", visita.FechaVisita);
                    cmd.Parameters.AddWithValue("@Diagnostico", visita.Diagnostico);
                    cmd.Parameters.AddWithValue("@Tratamiento", visita.Tratamiento);

                    SqlParameter outputId = new SqlParameter("@NewVisitaId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputId);

                    cmd.ExecuteNonQuery();
                    int newId = (int)outputId.Value;

                    return Ok(new { Message = "Visita registrada correctamente", VisitaId = newId });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al registrar la visita: {ex.Message}");
            }
        }
    }

    public class Visita
    {
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public DateTime FechaVisita { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
    }
}
