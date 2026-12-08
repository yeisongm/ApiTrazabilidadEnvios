using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IUbicacionService
    {
        /// <summary>
        /// Obtiene todas las ubicaciones activas.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de ubicaciones activas.</returns>
        Task<IReadOnlyList<UbicacionResponseDto>> ObtenerTodasActivasAsync(
            CancellationToken cancellationToken = default
        );
    }
}
