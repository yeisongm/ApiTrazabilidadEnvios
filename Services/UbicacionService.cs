using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Models;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class UbicacionService : IUbicacionService
    {
        private readonly IUbicacionRepository _ubicacionRepository;

        public UbicacionService(IUbicacionRepository ubicacionRepository)
        {
            _ubicacionRepository = ubicacionRepository;
        }

        // --------------------------------------------------
        // OBTENER TODAS LAS UBICACIONES ACTIVAS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todas las ubicaciones activas.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de ubicaciones activas.</returns>
        public async Task<IReadOnlyList<UbicacionResponseDto>> ObtenerTodasActivasAsync(
            CancellationToken cancellationToken = default)
        {
            // Consultamos todas las ubicaciones activas.
            IReadOnlyList<Ubicacion> ubicaciones =
                await _ubicacionRepository.ObtenerTodasActivasAsync(cancellationToken);

            // Convertimos los modelos en DTOs.
            return ubicaciones.Select(MapearUbicacionRespuesta).ToList();
        }

        // --------------------------------------------------
        // MAPEAR UBICACIÓN A DTO DE RESPUESTA
        // --------------------------------------------------
        /// <summary>
        /// Convierte un modelo Ubicacion en un UbicacionResponseDto.
        /// </summary>
        /// <param name="ubicacion">Objeto de tipo Ubicacion.</param>
        /// <returns>Objeto de tipo UbicacionResponseDto.</returns>
        private static UbicacionResponseDto MapearUbicacionRespuesta(Ubicacion ubicacion)
        {
            return new UbicacionResponseDto
            {
                Id = ubicacion.Id,
                Nombre = ubicacion.Nombre,
                TipoUbicacionId = ubicacion.TipoUbicacionId,
                TipoUbicacion = ubicacion.TipoUbicacionNombre,
                CiudadUbicacionId = ubicacion.CiudadUbicacionId,
                CiudadUbicacion = ubicacion.CiudadUbicacionNombre,
                DepartamentoUbicacion = ubicacion.DepartamentoUbicacionNombre
            };
        }
    }
}
