using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Models;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class EstadoEnvioService : IEstadoEnvioService
    {
        private readonly IEstadoEnvioRepository _estadoEnvioRepository;

        public EstadoEnvioService(IEstadoEnvioRepository estadoEnvioRepository)
        {
            _estadoEnvioRepository = estadoEnvioRepository;
        }

        // --------------------------------------------------
        // OBTENER TODOS LOS ESTADOS DE ENVÍO ACTIVOS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todos los estados de envío activos.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de estados activos ordenados por su secuencia.</returns>
        public async Task<IReadOnlyList<EstadoEnvioResponseDto>> ObtenerTodosActivosAsync(
            CancellationToken cancellationToken = default)
        {
            // Consultamos todos los estados activos.
            IReadOnlyList<EstadoEnvio> estados =
                await _estadoEnvioRepository.ObtenerTodosActivosAsync(cancellationToken);

            // Convertimos los modelos en DTOs.
            return estados.Select(MapearEstadoEnvioRespuesta).ToList();
        }

        // --------------------------------------------------
        // MAPEAR ESTADO DE ENVÍO A DTO DE RESPUESTA
        // --------------------------------------------------
        /// <summary>
        /// Convierte un modelo EstadoEnvio en un EstadoEnvioResponseDto.
        /// </summary>
        /// <param name="estado">Objeto de tipo EstadoEnvio.</param>
        /// <returns>Objeto de tipo EstadoEnvioResponseDto.</returns>
        private static EstadoEnvioResponseDto MapearEstadoEnvioRespuesta(EstadoEnvio estado)
        {
            return new EstadoEnvioResponseDto
            {
                Id = estado.Id,
                Nombre = estado.Nombre,
                Orden = estado.Orden
            };
        }
    }
}
