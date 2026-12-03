using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IClienteService
    {
        Task<IReadOnlyList<ClienteResponseDto>> ObtenerTodosAsync(
    CancellationToken cancellationToken = default);

        Task<ClienteResponseDto> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<ClienteResponseDto> CrearAsync(
            ClienteCreateDto clienteDto,
            CancellationToken cancellationToken = default);

        Task ActualizarAsync(
            int id,
            ClienteUpdateDto clienteDto,
            CancellationToken cancellationToken = default);

        Task InactivarAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
