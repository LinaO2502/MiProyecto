using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;  
using System;

namespace MiProyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PruebaConexionController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PruebaConexionController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("test")]
        public IActionResult TestConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return Ok("✅ Conexión exitosa a la base de datos.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("❌ Error al conectar: " + ex.Message);
            }
        }
    }
}
