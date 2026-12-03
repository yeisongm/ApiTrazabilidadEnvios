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
