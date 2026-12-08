using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/estados-envio")]
    public class EstadosEnvioController : ControllerBase
    {
        private readonly IEstadoEnvioService _estadoEnvioService;

        public EstadosEnvioController(IEstadoEnvioService estadoEnvioService)
        {
            _estadoEnvioService = estadoEnvioService;
        }

        // --------------------------------------------------
        // OBTENER TODOS LOS ESTADOS DE ENVÍO ACTIVOS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todos los estados de envío activos.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de estados de envío activos.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<EstadoEnvioResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<EstadoEnvioResponseDto>>> ObtenerTodosActivos(
            CancellationToken cancellationToken)
        {
            IReadOnlyList<EstadoEnvioResponseDto> estados =
                await _estadoEnvioService.ObtenerTodosActivosAsync(cancellationToken);

            return Ok(estados);
        }
    }
}
