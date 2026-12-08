using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IDireccionService
    {
        Task<IReadOnlyList<DireccionResponseDto>> ObtenerActivasPorClienteAsync(
            int clienteId,
            CancellationToken cancellationToken = default
        );
    }
}
