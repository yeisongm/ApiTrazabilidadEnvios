using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Models;

namespace ApiTrazabilidadEnvios.Repositories
{
    public interface IDireccionRepository
    {
        Task<IReadOnlyList<Direccion>> ObtenerActivasPorClienteAsync(
            int clienteId,
            CancellationToken cancellationToken = default);
    }
}
