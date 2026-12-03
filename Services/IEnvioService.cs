using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IEnvioService
    {
        Task<EnvioResponseDto> CrearAsync(
            EnvioCreateDto envioDto,
            CancellationToken cancellationToken = default);

        Task<EnvioResponseDto> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<EventoEnvioResponseDto>> ObtenerHistorialAsync(
            int envioId,
            CancellationToken cancellationToken = default);

    }
}
