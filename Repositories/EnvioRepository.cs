using System.Data;
using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Models;
using Microsoft.Data.SqlClient;

namespace ApiTrazabilidadEnvios.Repositories
{
    public class EnvioRepository : IEnvioRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public EnvioRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // --------------------------------------------------
        // COMPROBAR SI EXISTE UN NÚMERO DE GUÍA
        // --------------------------------------------------
        /// <summary>
        /// Determina si existe un envío con el número de guía especificado.
        /// </summary>
        /// <param name="numeroGuia">El número de guía a buscar.</param>
        /// <param name="cancellationToken">La instrucción de cancelación para la operación asincrónica.</param>
        /// <returns>Un task cuyo resultado es <see langword="true"/> si existe un envío con el número de guía especificado;
        /// o de lo contrario, <see langword="false"/>.</returns>
        public Task<bool> ExisteNumeroGuiaAsync(
            string numeroGuia,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Envio
                        WHERE NumeroGuia = @NumeroGuia
                    )
                    THEN 1 ELSE 0 END
                AS BIT);";

            return EjecutarConsultaExistenciaAsync(consulta,
                parametros =>
                {
                    parametros.Add(
                        "@NumeroGuia",
                        SqlDbType.VarChar,
                        20).Value = numeroGuia;
                },
                cancellationToken);
        }

        // --------------------------------------------------
        // COMPROBAR SI EXISTE UN CLIENTE ACTIVO
        // --------------------------------------------------
        /// <summary>
        /// Comprueba si existe un cliente activo con el identificador especificado.
        /// </summary>
        /// <param name="clienteId">Identificador del cliente que se va a consultar.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una tarea que representa la operación asincrónica. Su resultado es <c>true</c> si existe un cliente activo
        /// con el identificador especificado; de lo contrario, <c>false</c>.</returns>
        public Task<bool> ExisteClienteActivoAsync(
            int clienteId,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Cliente
                        WHERE Id = @ClienteId
                          AND Estado = 1
                    )
                    THEN 1 ELSE 0 END
                AS BIT);";

            return EjecutarConsultaExistenciaAsync(
                consulta,
                parametros =>
                {
                    parametros.Add(
                        "@ClienteId",
                        SqlDbType.Int).Value = clienteId;
                },
                cancellationToken);
        }

        // --------------------------------------------------
        // COMPROBAR SI UNA DIRECCIÓN ACTIVA PERTENECE
        // AL DESTINATARIO
        // --------------------------------------------------
        /// <summary>
        /// Comprueba si existe una dirección activa asociada al destinatario especificado.
        /// </summary>
        /// <param name="direccionDestinoId">Identificador de la dirección de destino.</param>
        /// <param name="destinatarioId">Identificador del destinatario propietario de la dirección.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una tarea que representa la operación asincrónica. Su resultado es true si la dirección está activa y
        /// pertenece al destinatario; de lo contrario, false.</returns>
        public Task<bool> ExisteDireccionActivaParaClienteAsync(
            int direccionDestinoId,
            int destinatarioId,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Direccion
                        WHERE Id = @DireccionDestinoId
                          AND ClienteId = @DestinatarioId
                          AND Estado = 1
                    )
                    THEN 1 ELSE 0 END
                AS BIT);";

            return EjecutarConsultaExistenciaAsync(consulta,
                parametros =>
                {
                    parametros.Add(
                        "@DireccionDestinoId",
                        SqlDbType.Int).Value = direccionDestinoId;

                    parametros.Add(
                        "@DestinatarioId",
                        SqlDbType.Int).Value = destinatarioId;
                },
                cancellationToken);
        }

        // --------------------------------------------------
        // COMPROBAR SI EXISTE UNA UBICACIÓN ACTIVA
        // --------------------------------------------------
        /// <summary>
        /// Determina si existe una ubicación activa.
        /// </summary>
        /// <param name="ubicacionId">Identificador de la ubicación.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una tarea que representa la operación asincrónica. El resultado es <see langword="true"/> si existe una
        /// ubicación activa con el identificador especificado; de lo contrario, <see langword="false"/>.</returns>
        public Task<bool> ExisteUbicacionActivaAsync(
            int ubicacionId,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT CAST(
                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM dbo.Ubicacion
                        WHERE Id = @UbicacionId
                          AND Estado = 1
                    )
                    THEN 1 ELSE 0 END
                AS BIT);";

            return EjecutarConsultaExistenciaAsync(consulta,
                parametros =>
                {
                    parametros.Add(
                        "@UbicacionId",
                        SqlDbType.Int).Value = ubicacionId;
                },
                cancellationToken);
        }

        // --------------------------------------------------
        // CREAR ENVÍO Y SU PRIMER EVENTO
        // --------------------------------------------------
        /// <summary>
        /// Crea un envío y registra su primer evento en la ubicación inicial especificada.
        /// </summary>
        /// <param name="envio">Los datos del envío que se va a crear.</param>
        /// <param name="ubicacionInicialId">El identificador de la ubicación inicial del envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>El identificador del envío creado.</returns>
        /// <exception cref="InvalidOperationException">El procedimiento almacenado no devuelve el identificador del envío o no existe un estado activo denominado
        /// Recibido.</exception>
        /// <exception cref="ConflictoException">El número de guía ya está registrado.</exception>
        /// <exception cref="ReglaNegocioException">Se incumple una regla de negocio o existe un conflicto informado por el procedimiento almacenado.</exception>
        /// <exception cref="RecursoNoEncontradoException">Una entidad requerida no existe.</exception>
        public async Task<int> CrearAsync(
            Envio envio,
            int ubicacionInicialId,
            CancellationToken cancellationToken = default)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand("dbo.usp_Envio_Crear", connection);

            command.CommandType = CommandType.StoredProcedure;

            // Número de guía.
            command.Parameters.Add(
                "@NumeroGuia",
                SqlDbType.VarChar,
                20).Value = envio.NumeroGuia;

            // Peso del envío.
            var parametroPeso = command.Parameters.Add(
                "@PesoKg",
                SqlDbType.Decimal);

            parametroPeso.Precision = 10;
            parametroPeso.Scale = 2;
            parametroPeso.Value = envio.PesoKg;

            // Identificadores de las relaciones.
            command.Parameters.Add(
                "@RemitenteId",
                SqlDbType.Int).Value = envio.RemitenteId;

            command.Parameters.Add(
                "@DestinatarioId",
                SqlDbType.Int).Value = envio.DestinatarioId;

            command.Parameters.Add(
                "@DireccionDestinoId",
                SqlDbType.Int).Value = envio.DireccionDestinoId;

            // Ubicación del primer evento.
            command.Parameters.Add(
                "@UbicacionInicialId",
                SqlDbType.Int).Value = ubicacionInicialId;

            try
            {
                object? resultado = await command.ExecuteScalarAsync(cancellationToken);

                if (resultado is null || resultado == DBNull.Value)
                {
                    throw new InvalidOperationException("El procedimiento no devolvió el ID del envío creado.");
                }

                return Convert.ToInt32(resultado);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new ConflictoException(
                    "El número de guía ya está registrado. Se debe generar uno nuevo.",
                    ex);
            }
            catch (SqlException ex) when (ex.Number is 51001 or 51002 or 51003)
            {
                throw new ReglaNegocioException(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 51004)
            {
                throw new RecursoNoEncontradoException(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 51005)
            {
                throw new ReglaNegocioException(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 51006)
            {
                throw new RecursoNoEncontradoException(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 51007)
            {
                throw new InvalidOperationException(
                    "No existe un estado activo llamado Recibido. " +
                    "Revisa la configuración de EstadoEnvio.",
                    ex);
            }
        }

        // --------------------------------------------------
        // OBTENER UN ENVÍO POR SU ID
        // --------------------------------------------------
        /// <summary>
        /// Obtiene el envío activo identificado por el identificador especificado.
        /// </summary>
        /// <param name="id">Identificador único del envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>El envío activo correspondiente al identificador; <see langword="null"/> si no existe.</returns>
        public async Task<Envio?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT
                    Id,
                    NumeroGuia,
                    FechaCreacion,
                    PesoKg,
                    RemitenteId,
                    DestinatarioId,
                    DireccionDestinoId,
                    Estado
                FROM dbo.Envio
                WHERE Id = @Id
                  AND Estado = 1;";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new Envio
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),

                NumeroGuia = reader.GetString(
                    reader.GetOrdinal("NumeroGuia")),

                FechaCreacion = reader.GetDateTime(
                    reader.GetOrdinal("FechaCreacion")),

                PesoKg = reader.GetDecimal(
                    reader.GetOrdinal("PesoKg")),

                RemitenteId = reader.GetInt32(
                    reader.GetOrdinal("RemitenteId")),

                DestinatarioId = reader.GetInt32(
                    reader.GetOrdinal("DestinatarioId")),

                DireccionDestinoId = reader.GetInt32(
                    reader.GetOrdinal("DireccionDestinoId")),

                Estado = reader.GetBoolean(
                    reader.GetOrdinal("Estado"))
            };
        }

        // --------------------------------------------------
        // OBTENER HISTORIAL DE EVENTOS DE UN ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Obtiene el historial de eventos activos de un envío, ordenado por fecha y hora.
        /// </summary>
        /// <param name="envioId">Identificador del envío cuyo historial se obtiene.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Lista de eventos activos asociados al envío.</returns>
        public async Task<List<EventoEnvio>> ObtenerHistorialEventosAsync(
            int envioId,
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT
                    Id,
                    EnvioId,
                    UbicacionId,
                    EstadoEnvioId,
                    FechaHora,
                    Estado,
                    EstadoEnvioNombre,
                    UbicacionNombre,
                    CiudadNombre
                FROM dbo.fn_Envio_ConsultarHistorialEventos(@EnvioId)
                ORDER BY FechaHora ASC, Id ASC;";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            command.Parameters.Add(
                "@EnvioId",
                SqlDbType.Int).Value = envioId;

            var eventos = new List<EventoEnvio>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                var evento = new EventoEnvio
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),

                    EnvioId = reader.GetInt32(reader.GetOrdinal("EnvioId")),

                    UbicacionId = reader.GetInt32(reader.GetOrdinal("UbicacionId")),

                    EstadoEnvioId = reader.GetInt32(reader.GetOrdinal("EstadoEnvioId")),

                    FechaHora = reader.GetDateTime(reader.GetOrdinal("FechaHora")),

                    Estado = reader.GetBoolean(reader.GetOrdinal("Estado")),

                    EstadoEnvioNombre = reader.GetString(reader.GetOrdinal("EstadoEnvioNombre")),

                    UbicacionNombre = reader.GetString(reader.GetOrdinal("UbicacionNombre")),

                    CiudadNombre = reader.GetString(reader.GetOrdinal("CiudadNombre"))
                };

                eventos.Add(evento);
            }

            return eventos;
        }

        // --------------------------------------------------
        // MÉTODO PRIVADO PARA CONSULTAS DE EXISTENCIA
        // --------------------------------------------------
        /// <summary>
        /// Ejecuta una consulta de existencia y devuelve si el resultado es verdadero.
        /// </summary>
        /// <param name="consulta">Consulta SQL que devuelve un único valor escalar.</param>
        /// <param name="configurarParametros">Acción que configura los parámetros SQL del comando.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>true si el resultado escalar existe y puede convertirse a verdadero; de lo contrario, false.</returns>
        private async Task<bool> EjecutarConsultaExistenciaAsync(
            string consulta,
            Action<SqlParameterCollection> configurarParametros,
            CancellationToken cancellationToken)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            configurarParametros(command.Parameters);

            object? resultado = await command.ExecuteScalarAsync(cancellationToken);

            return resultado is not null
                && resultado != DBNull.Value
                && Convert.ToBoolean(resultado);
        }
    }
}
