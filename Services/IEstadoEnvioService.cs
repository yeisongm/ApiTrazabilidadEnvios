using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IEstadoEnvioService
    {
        /// <summary>
        /// Obtiene todos los estados de envío activos.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de estados activos ordenados por su secuencia.</returns>
        Task<IReadOnlyList<EstadoEnvioResponseDto>> ObtenerTodosActivosAsync(
            CancellationToken cancellationToken = default
        );
    }
}
