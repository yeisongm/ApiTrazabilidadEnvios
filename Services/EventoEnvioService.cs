using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class EventoEnvioService : IEventoEnvioService
    {
        private readonly IEventoEnvioRepository _eventoEnvioRepository;

        public EventoEnvioService(
            IEventoEnvioRepository eventoEnvioRepository)
        {
            _eventoEnvioRepository = eventoEnvioRepository;
        }

        // --------------------------------------------------
        // REGISTRAR EVENTO DE ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Registra un evento envio asincronicamente.
        /// </summary>
        /// <param name="envioId">El identificador del envío.</param>
        /// <param name="eventoDto">La información del evento de envío a registrar.</param>
        /// <param name="cancellationToken">Un token que puede ser usado para solicitar la cancelación de la operación.</param>
        /// <returns>El identificador del evento de envío registrado.</returns>
        /// <exception cref="ReglaNegocioException">Lanzada cuando el identificador del envío, el identificador de la ubicación o el identificador del estado de envío es inválido.</exception>
        public async Task<int> RegistrarAsync(
            int envioId,
            EventoEnvioCreateDto eventoDto,
            CancellationToken cancellationToken = default)
        {
            // 1. Validar el identificador del envío.

            if (envioId <= 0)
            {
                throw new ReglaNegocioException("Debe proporcionar un identificador de envío válido.");
            }

            // 2. Validar la ubicación.

            if (eventoDto.UbicacionId <= 0)
            {
                throw new ReglaNegocioException("Debe seleccionar una ubicación válida.");
            }

            // 3. Validar el estado solicitado.

            if (eventoDto.EstadoEnvioId <= 0)
            {
                throw new ReglaNegocioException("Debe seleccionar un estado de envío válido.");
            }

            // 4. Registrar el acontecimiento mediante el repositorio.

            return await _eventoEnvioRepository.RegistrarAsync(
                envioId,
                eventoDto.UbicacionId,
                eventoDto.EstadoEnvioId,
                cancellationToken);
        }
    }
}
