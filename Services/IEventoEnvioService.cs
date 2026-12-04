using ApiTrazabilidadEnvios.DTOs;

namespace ApiTrazabilidadEnvios.Services
{
    public interface IEventoEnvioService
    {
        Task<int> RegistrarAsync(
            int envioId,
            EventoEnvioCreateDto eventoDto,
            CancellationToken cancellationToken = default);
    }
}
