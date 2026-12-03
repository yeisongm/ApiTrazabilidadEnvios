using Microsoft.AspNetCore.Mvc;
using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Services;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/envios")]
    public class EnviosController : ControllerBase
    {
        private const string RutaObtenerEnvioPorId = "ObtenerEnvioPorId";

        private readonly IEnvioService _envioService;

        public EnviosController(IEnvioService envioService)
        {
            _envioService = envioService;
        }

        // --------------------------------------------------
        // GET: api/envios/{id}
        // Obtener un envío por ID
        // --------------------------------------------------

        [HttpGet("{id:int}", Name = RutaObtenerEnvioPorId)]
        [ProducesResponseType(typeof(EnvioResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EnvioResponseDto>>
            ObtenerPorIdAsync(
                int id,
                CancellationToken cancellationToken)
        {
            var envio = await _envioService.ObtenerPorIdAsync(
                id,
                cancellationToken);

            return Ok(envio);
        }

        // --------------------------------------------------
        // GET: api/envios/{id}/eventos
        // Obtener historial de eventos de un envío
        // --------------------------------------------------

        [HttpGet("{id:int}/eventos")]
        [ProducesResponseType(typeof(IReadOnlyList<EventoEnvioResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<EventoEnvioResponseDto>>>
            ObtenerHistorialAsync(
                int id,
                CancellationToken cancellationToken)
        {
            var historial = await _envioService.ObtenerHistorialAsync(
                id,
                cancellationToken);

            return Ok(historial);
        }

        // --------------------------------------------------
        // POST: api/envios
        // Crear un envío
        // --------------------------------------------------

        [HttpPost]
        [ProducesResponseType(typeof(EnvioResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EnvioResponseDto>>
            CrearAsync(
                [FromBody] EnvioCreateDto envioDto,
                CancellationToken cancellationToken)
        {
            var envioCreado = await _envioService.CrearAsync(
                envioDto,
                cancellationToken);

            return CreatedAtRoute(
                RutaObtenerEnvioPorId,
                new { id = envioCreado.Id },
                envioCreado);
        }
    }
}
