using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Models;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // --------------------------------------------------
        // CONSULTAR TODOS LOS CLIENTES ACTIVOS
        // --------------------------------------------------

        public async Task<IReadOnlyList<ClienteResponseDto>> ObtenerTodosAsync(
            CancellationToken cancellationToken = default)
        {
            var clientes = await _clienteRepository.ObtenerTodosAsync(cancellationToken);

            return clientes
                .Select(MapearRespuesta)
                .ToList();
        }

        // --------------------------------------------------
        // CONSULTAR UN CLIENTE POR ID
        // --------------------------------------------------

        public async Task<ClienteResponseDto> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var cliente = await _clienteRepository.ObtenerPorIdAsync(id, cancellationToken);

            if (cliente is null)
            {
                throw new RecursoNoEncontradoException($"No se encontró un cliente activo con el ID {id}.");
            }

            return MapearRespuesta(cliente);
        }

        // --------------------------------------------------
        // CREAR CLIENTE
        // --------------------------------------------------

        public async Task<ClienteResponseDto> CrearAsync(
            ClienteCreateDto clienteDto,
            CancellationToken cancellationToken = default)
        {
            var cliente = new Cliente
            {
                Identificacion = clienteDto.Identificacion.Trim(),
                Nombre = clienteDto.Nombre.Trim(),
                Apellido = clienteDto.Apellido.Trim(),
                Correo = NormalizarCampoOpcional(clienteDto.Correo),
                Telefono = NormalizarCampoOpcional(clienteDto.Telefono),
                Estado = true
            };

            ValidarMedioContacto(cliente.Correo, cliente.Telefono);

            await ValidarDuplicadosAsync(
                cliente.Identificacion,
                cliente.Correo,
                null,
                cancellationToken);

            int nuevoId = await _clienteRepository.CrearAsync(cliente, cancellationToken);

            cliente.Id = nuevoId;

            return MapearRespuesta(cliente);
        }

        // --------------------------------------------------
        // ACTUALIZAR CLIENTE
        // --------------------------------------------------

        public async Task ActualizarAsync(
            int id,
            ClienteUpdateDto clienteDto,
            CancellationToken cancellationToken = default)
        {
            var clienteActual = await _clienteRepository.ObtenerPorIdAsync(id, cancellationToken);

            if (clienteActual is null)
            {
                throw new RecursoNoEncontradoException($"No se encontró un cliente activo con el ID {id}.");
            }

            var cliente = new Cliente
            {
                Id = id,
                Identificacion = clienteDto.Identificacion.Trim(),
                Nombre = clienteDto.Nombre.Trim(),
                Apellido = clienteDto.Apellido.Trim(),
                Correo = NormalizarCampoOpcional(clienteDto.Correo),
                Telefono = NormalizarCampoOpcional(clienteDto.Telefono),
                Estado = clienteActual.Estado
            };

            ValidarMedioContacto(cliente.Correo, cliente.Telefono);

            await ValidarDuplicadosAsync(
                cliente.Identificacion,
                cliente.Correo,
                id,
                cancellationToken);

            bool actualizado = await _clienteRepository.ActualizarAsync(
                id,
                cliente,
                cancellationToken);

            if (!actualizado)
            {
                throw new RecursoNoEncontradoException(
                    $"No se pudo actualizar el cliente con ID {id}. " +
                    "Es posible que haya sido inactivado o eliminado.");
            }
        }

        // --------------------------------------------------
        // INACTIVAR CLIENTE
        // --------------------------------------------------

        public async Task InactivarAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            bool inactivado = await _clienteRepository.InactivarAsync(
                id,
                cancellationToken);

            if (!inactivado)
            {
                throw new RecursoNoEncontradoException($"No se encontró un cliente activo con el ID {id}.");
            }
        }

        // --------------------------------------------------
        // VALIDAR IDENTIFICACIÓN Y CORREO DUPLICADOS
        // --------------------------------------------------

        private async Task ValidarDuplicadosAsync(
            string identificacion,
            string? correo,
            int? excluirId,
            CancellationToken cancellationToken)
        {
            bool identificacionExiste = await _clienteRepository.ExisteIdentificacionAsync(
                    identificacion,
                    excluirId,
                    cancellationToken);

            if (identificacionExiste)
            {
                throw new ConflictoException("Ya existe un cliente registrado con esa identificación.");
            }

            if (correo is not null)
            {
                bool correoExiste =
                    await _clienteRepository.ExisteCorreoAsync(
                        correo,
                        excluirId,
                        cancellationToken);

                if (correoExiste)
                {
                    throw new ConflictoException("Ya existe un cliente registrado con ese correo electrónico.");
                }
            }
        }

        // --------------------------------------------------
        // VALIDAR MEDIOS DE CONTACTO
        // --------------------------------------------------

        private static void ValidarMedioContacto(string? correo, string? telefono)
        {
            if (correo is null && telefono is null)
            {
                throw new ReglaNegocioException("El cliente debe tener al menos un medio de contacto: correo electrónico o teléfono.");
            }
        }

        // --------------------------------------------------
        // NORMALIZAR CAMPOS OPCIONALES
        // --------------------------------------------------

        private static string? NormalizarCampoOpcional(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            return valor.Trim();
        }

        // --------------------------------------------------
        // MAPEAR MODELO A DTO DE RESPUESTA
        // --------------------------------------------------

        private static ClienteResponseDto MapearRespuesta(Cliente cliente)
        {
            return new ClienteResponseDto
            {
                Id = cliente.Id,
                Identificacion = cliente.Identificacion,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Correo = cliente.Correo,
                Telefono = cliente.Telefono
            };
        }
    }
}
