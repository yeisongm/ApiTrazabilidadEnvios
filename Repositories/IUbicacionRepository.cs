using ApiTrazabilidadEnvios.Models;

namespace ApiTrazabilidadEnvios.Repositories
{
    public interface IUbicacionRepository
    {
        /// <summary>
        /// Obtiene todas las ubicaciones activas.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de ubicaciones activas.</returns>
        Task<IReadOnlyList<Ubicacion>> ObtenerTodasActivasAsync(
            CancellationToken cancellationToken = default
        );
    }
}
