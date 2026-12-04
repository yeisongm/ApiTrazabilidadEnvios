using ApiTrazabilidadEnvios.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosticoController : ControllerBase
    {
        private readonly SqlConnectionFactory _connectionFactory;
        private readonly ILogger<DiagnosticoController> _logger;

        public DiagnosticoController(
            SqlConnectionFactory connectionFactory,
            ILogger<DiagnosticoController> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        /// <summary>
        /// Comprueba la conectividad con SQL Server y identifica la base de datos activa.
        /// </summary>
        /// <param name="cancellationToken">Un token que cancela la verificación de conexión.</param>
        /// <returns>Un resultado de acción con el estado de la conexión y el nombre de la base de datos, o un estado HTTP 503 o 499 si la conexión
        /// falla o es cancelada.</returns>
        [HttpGet("conexion")]
        public async Task<IActionResult> VerificarConexion(
            CancellationToken cancellationToken)
        {
            try
            {
                await using var connection = _connectionFactory.CreateConnection();

                await connection.OpenAsync(cancellationToken);

                await using var command = new SqlCommand("SELECT DB_NAME();", connection);

                var nombreBaseDatos = (string?)await command.ExecuteScalarAsync(cancellationToken);

                return Ok(new
                {
                    conectado = true,
                    mensaje = "Conexión exitosa.",
                    baseDatos = nombreBaseDatos
                });
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al comprobar la conexión con SQL Server.");

                return StatusCode(503, new
                {
                    conectado = false,
                    mensaje = "No fue posible conectar con SQL Server."
                });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode(499, new
                {
                    conectado = false,
                    mensaje = "La solicitud fue cancelada."
                });
            }
        }
    }
}
