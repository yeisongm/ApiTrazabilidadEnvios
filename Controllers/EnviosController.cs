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

        private const string RutaObtenerHistorialEventos = "ObtenerHistorialEventos";

        private readonly IEnvioService _envioService;
        private readonly IEventoEnvioService _eventoEnvioService;

        public EnviosController(IEnvioService envioService, IEventoEnvioService eventoEnvioService)
        {
            _envioService = envioService;
            _eventoEnvioService = eventoEnvioService;
        }

        // --------------------------------------------------
        // GET: api/envios/{id}
        // Obtener un envío por ID
        // --------------------------------------------------
        /// <summary>
        /// Obtiene un envío por su identificador.
        /// </summary>
        /// <param name="id">Identificador del envío.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>Una respuesta HTTP con el envío solicitado o un estado 404 si no existe.</returns>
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
        /// <summary>
        /// Obtiene el historial de eventos asociado al envío identificado.
        /// </summary>
        /// <param name="id">Identificador del envío cuyo historial se solicita.</param>
        /// <param name="cancellationToken">Token utilizado para cancelar la operación.</param>
        /// <returns>Una lista de solo lectura de eventos del envío; NotFound cuando el envío no existe.</returns>
        [HttpGet("{id:int}/eventos", Name = RutaObtenerHistorialEventos)]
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
        /// <summary>
        /// Crea un nuevo envío.
        /// </summary>
        /// <remarks>Devuelve 201 si el envío se crea correctamente, 400 si los datos son inválidos, 404
        /// si no se encuentra el recurso requerido, o 409 si existe un conflicto.</remarks>
        /// <param name="envioDto">Los datos del envío que se va a crear.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>El envío creado junto con su ubicación.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(EnvioResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EnvioResponseDto>>
            CrearAsync([FromBody] EnvioCreateDto envioDto,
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

        // --------------------------------------------------
        // POST: api/envios/{id}/eventos
        // Registrar un nuevo evento de seguimiento
        // --------------------------------------------------
        /// <summary>
        /// Registra un nuevo evento de seguimiento para el envío especificado.
        /// </summary>
        /// <remarks>Devuelve 400 si los datos son inválidos, 404 si el envío no existe y 409 si existe un
        /// conflicto.</remarks>
        /// <param name="id">Identificador del envío.</param>
        /// <param name="eventoDto">Datos del evento de seguimiento que se va a registrar.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>El evento registrado con su identificador y el identificador del envío.</returns>
        [HttpPost("{id:int}/eventos")]
        [ProducesResponseType(typeof(EventoEnvioRegistroResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EventoEnvioRegistroResponseDto>>
            RegistrarEventoAsync(
                int id,
                [FromBody] EventoEnvioCreateDto eventoDto,
                CancellationToken cancellationToken)
        {
            int eventoId = await _eventoEnvioService.RegistrarAsync(
                id,
                eventoDto,
                cancellationToken);

            var respuesta = new EventoEnvioRegistroResponseDto
            {
                Id = eventoId,
                EnvioId = id
            };

            return CreatedAtRoute(
                RutaObtenerHistorialEventos,
                new { id },
                respuesta);
        }

    }
}
