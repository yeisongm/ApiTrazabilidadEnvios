using Microsoft.AspNetCore.Mvc;
using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Services;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private const string RutaObtenerClientePorId = "ObtenerClientePorId";
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // --------------------------------------------------
        // GET: api/clientes
        // Obtener todos los clientes activos
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todos los clientes activos.
        /// </summary>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>Una lista de solo lectura de clientes activos.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ClienteResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ClienteResponseDto>>> ObtenerTodosAsync(CancellationToken cancellationToken)
        {
            var clientes = await _clienteService.ObtenerTodosAsync(
                cancellationToken);

            return Ok(clientes);
        }

        // --------------------------------------------------
        // GET: api/clientes/{id}
        // Obtener un cliente por ID
        // --------------------------------------------------
        /// <summary>
        /// Obtiene un cliente mediante su identificador.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <param name="cancellationToken">Token utilizado para observar la solicitud de cancelación.</param>
        /// <returns>Una respuesta HTTP con el cliente encontrado.</returns>
        [HttpGet("{id:int}", Name = RutaObtenerClientePorId)]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ClienteResponseDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(
                id,
                cancellationToken);

            return Ok(cliente);
        }

        // --------------------------------------------------
        // POST: api/clientes
        // Crear un cliente
        // --------------------------------------------------
        /// <summary>
        /// Crea un cliente.
        /// </summary>
        /// <param name="clienteDto">Datos del cliente que se va a crear.</param>
        /// <param name="cancellationToken">Token utilizado para cancelar la operación.</param>
        /// <returns>El cliente creado y la ubicación de acceso.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<ClienteResponseDto>> CrearAsync([FromBody] ClienteCreateDto clienteDto, CancellationToken cancellationToken)
        {
            var clienteCreado = await _clienteService.CrearAsync(
                clienteDto,
                cancellationToken);

            return CreatedAtRoute(
                RutaObtenerClientePorId,
                new { id = clienteCreado.Id },
                clienteCreado);
        }

        // --------------------------------------------------
        // PUT: api/clientes/{id}
        // Actualizar un cliente
        // --------------------------------------------------
        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        /// <param name="id">Identificador del cliente que se actualizará.</param>
        /// <param name="clienteDto">Datos nuevos del cliente.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una respuesta HTTP sin contenido.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ActualizarAsync(int id, [FromBody] ClienteUpdateDto clienteDto, CancellationToken cancellationToken)
        {
            await _clienteService.ActualizarAsync(
                id,
                clienteDto,
                cancellationToken);

            return NoContent();
        }

        // --------------------------------------------------
        // DELETE: api/clientes/{id}
        // Inactivar un cliente
        // --------------------------------------------------
        /// <summary>
        /// Inactiva un cliente.
        /// </summary>
        /// <param name="id">El identificador del cliente que se va a inactivar.</param>
        /// <param name="cancellationToken">El token usado para cancelar la operación.</param>
        /// <returns>Una respuesta 204 No Content cuando el cliente se inactiva correctamente.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> InactivarAsync(int id, CancellationToken cancellationToken)
        {
            await _clienteService.InactivarAsync(
                id,
                cancellationToken);

            return NoContent();
        }
    }
}
