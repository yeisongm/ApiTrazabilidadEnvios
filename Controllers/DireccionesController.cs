using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/clientes/{clienteId:int}/direcciones")]
    public class DireccionesController : ControllerBase
    {
        private readonly IDireccionService _direccionService;

        public DireccionesController(IDireccionService direccionService)
        {
            _direccionService = direccionService;
        }

        // --------------------------------------------------
        // OBTENER LAS DIRECCIONES ACTIVAS DE UN CLIENTE
        // --------------------------------------------------
        /// <summary>
        /// Obtiene las direcciones activas asociadas a un cliente.
        /// </summary>
        /// <param name="clienteId">Identificador del cliente.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de direcciones activas del cliente.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<DireccionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<DireccionResponseDto>>> ObtenerActivasPorCliente(
            int clienteId,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<DireccionResponseDto> direcciones =
                await _direccionService.ObtenerActivasPorClienteAsync(
                    clienteId,
                    cancellationToken
                );

            return Ok(direcciones);
        }
    }
}
