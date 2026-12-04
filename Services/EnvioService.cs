using ApiTrazabilidadEnvios.DTOs;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Models;
using ApiTrazabilidadEnvios.Repositories;

namespace ApiTrazabilidadEnvios.Services
{
    public class EnvioService : IEnvioService
    {
        private const int MaxIntentosGeneracionGuia = 5;

        private readonly IEnvioRepository _envioRepository;
        private readonly INumeroGuiaGenerator _numeroGuiaGenerator;

        public EnvioService(IEnvioRepository envioRepository, INumeroGuiaGenerator numeroGuiaGenerator)
        {
            _envioRepository = envioRepository;
            _numeroGuiaGenerator = numeroGuiaGenerator;
        }

        // --------------------------------------------------
        // CREAR ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Crea un envío después de validar los datos, los clientes, la dirección de destino y la ubicación inicial.
        /// </summary>
        /// <param name="envioDto">Datos utilizados para crear el envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Información del envío creado.</returns>
        /// <exception cref="ReglaNegocioException">La dirección de destino no existe, está inactiva o no pertenece al destinatario.</exception>
        /// <exception cref="RecursoNoEncontradoException">No existe una ubicación inicial activa con el identificador especificado.</exception>
        public async Task<EnvioResponseDto> CrearAsync(
            EnvioCreateDto envioDto,
            CancellationToken cancellationToken = default)
        {
            // 1. Validar los datos básicos.
            ValidarDatos(envioDto);

            // 2. Verificar que el remitente esté activo.
            await ValidarClienteActivoAsync(
                envioDto.RemitenteId,
                "remitente",
                cancellationToken);

            // 3. Verificar que el destinatario esté activo.
            // Si ambos roles corresponden al mismo cliente,
            // no necesitamos consultar dos veces.
            if (envioDto.DestinatarioId != envioDto.RemitenteId)
            {
                await ValidarClienteActivoAsync(
                    envioDto.DestinatarioId,
                    "destinatario",
                    cancellationToken);
            }

            // 4. Verificar que la dirección esté activa
            // y pertenezca al destinatario.
            bool direccionValida =
                await _envioRepository.ExisteDireccionActivaParaClienteAsync(
                    envioDto.DireccionDestinoId,
                    envioDto.DestinatarioId,
                    cancellationToken);

            if (!direccionValida)
            {
                throw new ReglaNegocioException(
                    "La dirección de destino no existe, está inactiva " +
                    "o no pertenece al destinatario seleccionado.");
            }

            // 5. Verificar que la ubicación inicial esté activa.
            bool ubicacionValida =
                await _envioRepository.ExisteUbicacionActivaAsync(
                    envioDto.UbicacionInicialId,
                    cancellationToken);

            if (!ubicacionValida)
            {
                throw new RecursoNoEncontradoException(
                    $"No se encontró una ubicación activa con el ID " +
                    $"{envioDto.UbicacionInicialId}.");
            }

            // 6. Generar una guía única y registrar el envío.
            return await CrearConNumeroGuiaUnicoAsync(
                envioDto,
                cancellationToken);
        }

        // --------------------------------------------------
        // OBTENER HISTORIAL DE EVENTOS DE UN ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Obtiene el historial de eventos activos de un envío.
        /// </summary>
        /// <param name="envioId">Identificador del envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Lista de solo lectura con los eventos del envío.</returns>
        /// <exception cref="RecursoNoEncontradoException">Se produce cuando no existe un envío activo con el identificador especificado.</exception>
        public async Task<IReadOnlyList<EventoEnvioResponseDto>> ObtenerHistorialAsync(
            int envioId,
            CancellationToken cancellationToken = default)
        {
            // 1. Comprobar que el envío exista y esté activo.
            var envio = await _envioRepository.ObtenerPorIdAsync(
                envioId,
                cancellationToken);

            if (envio is null)
            {
                throw new RecursoNoEncontradoException($"No se encontró un envío activo con el ID {envioId}.");
            }

            // 2. Obtener los eventos activos del envío.
            List<EventoEnvio> eventos =
                await _envioRepository.ObtenerHistorialEventosAsync(
                    envioId,
                    cancellationToken);

            // 3. Convertir cada evento en su DTO de respuesta.
            return eventos
                .Select(MapearEventoRespuesta)
                .ToList();
        }

        // --------------------------------------------------
        // MAPEAR EVENTO A DTO DE RESPUESTA
        // --------------------------------------------------
        /// <summary>
        /// Mapea un evento de envío a su DTO de respuesta.
        /// </summary>
        /// <param name="evento">Evento de envío que se convierte al DTO.</param>
        /// <returns>DTO de respuesta que contiene los datos del evento de envío.</returns>
        private static EventoEnvioResponseDto MapearEventoRespuesta(EventoEnvio evento)
        {
            return new EventoEnvioResponseDto
            {
                Id = evento.Id,

                EnvioId = evento.EnvioId,

                EstadoEnvioId = evento.EstadoEnvioId,

                EstadoEnvio = evento.EstadoEnvioNombre,

                UbicacionId = evento.UbicacionId,

                Ubicacion = evento.UbicacionNombre,

                Ciudad = evento.CiudadNombre,

                FechaHora = evento.FechaHora
            };
        }

        // --------------------------------------------------
        // VALIDAR DATOS BÁSICOS
        // --------------------------------------------------
        /// <summary>
        /// Valida los datos básicos requeridos para crear un envío.
        /// </summary>
        /// <param name="envioDto">Datos del envío que contienen el peso y los identificadores requeridos.</param>
        /// <exception cref="ReglaNegocioException">El peso o algún identificador requerido no tiene un valor válido.</exception>
        private static void ValidarDatos(EnvioCreateDto envioDto)
        {
            if (envioDto.PesoKg <= 0 ||
                envioDto.PesoKg > 99999999.99m)
            {
                throw new ReglaNegocioException(
                    "El peso debe ser mayor que cero y no superar " +
                    "99.999.999,99 kg.");
            }

            if (decimal.Round(envioDto.PesoKg, 2) != envioDto.PesoKg)
            {
                throw new ReglaNegocioException(
                    "El peso del envío no puede tener más de dos decimales.");
            }

            if (envioDto.RemitenteId <= 0)
            {
                throw new ReglaNegocioException(
                    "Debe seleccionar un remitente válido.");
            }

            if (envioDto.DestinatarioId <= 0)
            {
                throw new ReglaNegocioException(
                    "Debe seleccionar un destinatario válido.");
            }

            if (envioDto.DireccionDestinoId <= 0)
            {
                throw new ReglaNegocioException(
                    "Debe seleccionar una dirección de destino válida.");
            }

            if (envioDto.UbicacionInicialId <= 0)
            {
                throw new ReglaNegocioException(
                    "Debe seleccionar una ubicación inicial válida.");
            }
        }

        // --------------------------------------------------
        // VALIDAR QUE UN CLIENTE EXISTA Y ESTÉ ACTIVO
        // --------------------------------------------------
        /// <summary>
        /// Valida que exista un cliente activo con el identificador especificado.
        /// </summary>
        /// <param name="clienteId">Identificador del cliente que se va a validar.</param>
        /// <param name="rol">Nombre del rol asociado al cliente, utilizado en el mensaje de error.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una tarea que representa la operación de validación.</returns>
        /// <exception cref="RecursoNoEncontradoException">Se produce cuando no existe un cliente activo con el identificador especificado.</exception>
        private async Task ValidarClienteActivoAsync(
            int clienteId,
            string rol,
            CancellationToken cancellationToken)
        {
            bool clienteActivo =
                await _envioRepository.ExisteClienteActivoAsync(
                    clienteId,
                    cancellationToken);

            if (!clienteActivo)
            {
                throw new RecursoNoEncontradoException($"No se encontró un {rol} activo con el ID {clienteId}.");
            }
        }

        // --------------------------------------------------
        // GENERAR UNA GUÍA ÚNICA Y REGISTRAR EL ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Crea un envío con un número de guía único.
        /// </summary>
        /// <remarks>Genera el número de guía y reintenta la creación cuando se produce una
        /// colisión.</remarks>
        /// <param name="envioDto">Datos del envío que se va a crear.</param>
        /// <param name="cancellationToken">Token utilizado para cancelar la operación.</param>
        /// <returns>Respuesta del envío creado.</returns>
        /// <exception cref="InvalidOperationException">Se produce cuando no se puede generar un número de guía único o recuperar la información del envío
        /// registrado.</exception>
        private async Task<EnvioResponseDto> CrearConNumeroGuiaUnicoAsync(
            EnvioCreateDto envioDto,
            CancellationToken cancellationToken)
        {
            Exception? ultimoConflicto = null;

            for (int intento = 1; intento <= MaxIntentosGeneracionGuia; intento++)
            {
                // Generar una nueva guía.
                string numeroGuia = _numeroGuiaGenerator.Generar();

                // Comprobar si ya está registrada.
                bool guiaExiste =
                    await _envioRepository.ExisteNumeroGuiaAsync(
                        numeroGuia,
                        cancellationToken);

                // Si ya existe, generar otra.
                if (guiaExiste)
                {
                    continue;
                }

                var envio = new Envio
                {
                    NumeroGuia = numeroGuia,
                    PesoKg = envioDto.PesoKg,
                    RemitenteId = envioDto.RemitenteId,
                    DestinatarioId = envioDto.DestinatarioId,
                    DireccionDestinoId = envioDto.DireccionDestinoId
                };

                try
                {
                    // Registrar el envío y su primer evento.
                    int nuevoId = await _envioRepository.CrearAsync(
                        envio,
                        envioDto.UbicacionInicialId,
                        cancellationToken);

                    // Recuperar el registro con los valores
                    // generados por SQL Server.
                    var envioCreado =
                        await _envioRepository.ObtenerPorIdAsync(
                            nuevoId,
                            cancellationToken);

                    if (envioCreado is null)
                    {
                        throw new InvalidOperationException(
                            "El envío fue registrado, pero no se pudo " +
                            "recuperar su información.");
                    }

                    return MapearRespuesta(envioCreado);
                }
                catch (ConflictoException ex)
                {
                    // Puede ocurrir una colisión entre la comprobación
                    // previa y la inserción en SQL Server.
                    ultimoConflicto = ex;
                }
            }

            throw new InvalidOperationException(
                $"No fue posible generar un número de guía único " +
                $"después de {MaxIntentosGeneracionGuia} intentos.",
                ultimoConflicto);
        }

        // --------------------------------------------------
        // OBTENER ENVÍO POR ID
        // --------------------------------------------------
        /// <summary>
        /// Obtiene un envío activo mediante su identificador.
        /// </summary>
        /// <param name="id">Identificador del envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Los datos de respuesta del envío solicitado.</returns>
        /// <exception cref="RecursoNoEncontradoException">El envío activo solicitado no existe.</exception>
        public async Task<EnvioResponseDto> ObtenerPorIdAsync(int id,
            CancellationToken cancellationToken = default)
        {
            var envio = await _envioRepository.ObtenerPorIdAsync(
                id,
                cancellationToken);

            if (envio is null)
            {
                throw new RecursoNoEncontradoException($"No se encontró un envío activo con el ID {id}.");
            }

            return MapearRespuesta(envio);
        }

        // --------------------------------------------------
        // MAPEAR MODELO A DTO DE RESPUESTA
        // --------------------------------------------------
        /// <summary>
        /// Mapea los datos del modelo de envío a un DTO de respuesta.
        /// </summary>
        /// <param name="envio">El modelo de envío a mapear.</param>
        /// <returns>Un DTO de respuesta que contiene los datos del envío mapeados.</returns>
        private static EnvioResponseDto MapearRespuesta(Envio envio)
        {
            return new EnvioResponseDto
            {
                Id = envio.Id,
                NumeroGuia = envio.NumeroGuia,
                FechaCreacion = envio.FechaCreacion,
                PesoKg = envio.PesoKg,
                RemitenteId = envio.RemitenteId,
                DestinatarioId = envio.DestinatarioId,
                DireccionDestinoId = envio.DireccionDestinoId
            };
        }
    }
}
