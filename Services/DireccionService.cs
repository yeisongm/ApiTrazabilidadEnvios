using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Models;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class DireccionService : IDireccionService
    {
        private readonly IDireccionRepository _direccionRepository;
        private readonly IClienteService _clienteService;

        public DireccionService(IDireccionRepository direccionRepository, IClienteService clienteService)
        {
            _direccionRepository = direccionRepository;
            _clienteService = clienteService;
        }

        // --------------------------------------------------
        // OBTENER LAS DIRECCIONES ACTIVAS DE UN CLIENTE
        // --------------------------------------------------
        /// <summary>
        /// Obtiene las direcciones activas asociadas a un cliente.
        /// </summary>
        /// <param name="clienteId">Identificador del cliente.</param>
        /// <param name="cancellationToken">Token utilizado para cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura con las direcciones activas del cliente.</returns>
        public async Task<IReadOnlyList<DireccionResponseDto>> ObtenerActivasPorClienteAsync(int clienteId,
            CancellationToken cancellationToken = default)
        {

            // 1. Verificar que el cliente esté activo.
            await _clienteService.ObtenerPorIdAsync(clienteId, cancellationToken);

            // 2. Obtener las direcciones activas del cliente.
            IReadOnlyList<Direccion> direcciones = await _direccionRepository.ObtenerActivasPorClienteAsync(
                clienteId,
                cancellationToken
                );

            // 3. Convertir cada dirección en su DTO de respuesta.
            return direcciones.Select(MapearDireccionRespuesta).ToList();
        }

        // --------------------------------------------------
        // MAPEAR DIRECCIÓN A DTO DE RESPUESTA
        // --------------------------------------------------
        /// <summary>
        /// Convierte un modelo Direccion en un DireccionResponseDto.
        /// </summary>
        /// <param name="direccion">Objeto de tipo Direccion.</param>
        /// <returns>Objeto de tipo DireccionResponseDto.</returns>
        private static DireccionResponseDto MapearDireccionRespuesta(Direccion direccion)
        {
            return new DireccionResponseDto
            {
                Id = direccion.Id,
                Descripcion = direccion.Descripcion,
                ClienteId = direccion.ClienteId,
                CiudadDestinoId = direccion.CiudadDestinoId,
                CiudadDestino = direccion.CiudadDestinoNombre,
                DepartamentoDestino = direccion.DepartamentoDestinoNombre
            };
        }

    }
}
