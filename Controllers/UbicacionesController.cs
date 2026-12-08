using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTrazabilidadEnvios.Controllers
{
    [ApiController]
    [Route("api/ubicaciones")]
    public class UbicacionesController : ControllerBase
    {
        private readonly IUbicacionService _ubicacionService;

        public UbicacionesController(IUbicacionService ubicacionService)
        {
            _ubicacionService = ubicacionService;
        }

        // --------------------------------------------------
        // OBTENER TODAS LAS UBICACIONES ACTIVAS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todas las ubicaciones activas.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de ubicaciones activas.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<UbicacionResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<UbicacionResponseDto>>> ObtenerTodasActivas(
            CancellationToken cancellationToken)
        {
            IReadOnlyList<UbicacionResponseDto> ubicaciones =
                await _ubicacionService.ObtenerTodasActivasAsync(cancellationToken);

            return Ok(ubicaciones);
        }
    }
}
