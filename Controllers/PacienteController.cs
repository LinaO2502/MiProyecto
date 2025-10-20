using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using MiProyecto.Models;

namespace MiProyecto.Controllers
{
    
        [Route("api/[controller]")]
        [ApiController]
        public class PacienteController : ControllerBase
        {
            private readonly IConfiguration _configuration;

            public PacienteController(IConfiguration configuration)
            {
                _configuration = configuration;
            }

        [HttpPost("registrar")]

            public IActionResult RegistrarPaciente([FromBody] Paciente paciente)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SP_INSPACIENTE", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TipoIdentificacion", paciente.TipoIdentificacion);
                        cmd.Parameters.AddWithValue("@NumeroDocumento", paciente.NumeroDocumento);
                        cmd.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                        cmd.Parameters.AddWithValue("@Apellido", paciente.Apellido);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento);
                        cmd.Parameters.AddWithValue("@Correo", paciente.Correo);
                        cmd.Parameters.AddWithValue("@Genero", paciente.Genero);
                        cmd.Parameters.AddWithValue("@Direccion", paciente.Direccion);
                        cmd.Parameters.AddWithValue("@Telefono", paciente.Telefono);

                        SqlParameter outputId = new SqlParameter("@NewPacienteId", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputId);

                        cmd.ExecuteNonQuery();
                        int newId = (int)outputId.Value;

                        return Ok(new { Message = "Paciente registrado correctamente", IdTipoIdentificacion = newId });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Error al registrar el Paciente: {ex.Message}");
                }
            }
        }
}
