using System.Data;
using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Exceptions;
using Microsoft.Data.SqlClient;


namespace ApiTrazabilidadEnvios.Repositories
{
    public class EventoEnvioRepository : IEventoEnvioRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public EventoEnvioRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // --------------------------------------------------
        // REGISTRAR EVENTO DE ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Registra un evento de envío y devuelve el identificador del evento creado.
        /// </summary>
        /// <param name="envioId">Identificador del envío al que pertenece el evento.</param>
        /// <param name="ubicacionId">Identificador de la ubicación donde ocurre el evento.</param>
        /// <param name="estadoEnvioId">Identificador del estado que se registra para el envío.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Identificador del evento de envío registrado.</returns>
        /// <exception cref="InvalidOperationException">El procedimiento no devolvió un identificador o no existen estados de envío activos configurados.</exception>
        /// <exception cref="ConflictoException">Ya existe un evento para el envío en ese instante, el envío no tiene un evento activo, alcanzó su estado
        /// final o se intenta retroceder o omitir estados.</exception>
        /// <exception cref="RecursoNoEncontradoException">El envío, la ubicación o el estado solicitado no existe o está inactivo.</exception>
        public async Task<int> RegistrarAsync(
            int envioId,
            int ubicacionId,
            int estadoEnvioId,
            CancellationToken cancellationToken = default)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand("dbo.usp_EventoEnvio_Registrar", connection);

            command.CommandType = CommandType.StoredProcedure;

            // Identificador del envío.
            command.Parameters.Add(
                "@EnvioId",
                SqlDbType.Int).Value = envioId;

            // Ubicación donde ocurre el acontecimiento.
            command.Parameters.Add(
                "@UbicacionId",
                SqlDbType.Int).Value = ubicacionId;

            // Estado que se desea registrar.
            command.Parameters.Add(
                "@EstadoEnvioId",
                SqlDbType.Int).Value = estadoEnvioId;

            try
            {
                object? resultado = await command.ExecuteScalarAsync(cancellationToken);

                if (resultado is null || resultado == DBNull.Value)
                {
                    throw new InvalidOperationException("El procedimiento no devolvió el ID del evento registrado.");
                }

                return Convert.ToInt32(resultado);
            }

            // ----------------------------------------------
            // MANEJO DE ERRORES DE SQL SERVER
            // ----------------------------------------------

            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new ConflictoException("Ya existe un evento para este envío en ese instante.", ex);
            }

            // El envío no existe o está inactivo.
            catch (SqlException ex) when (ex.Number == 51101)
            {
                throw new RecursoNoEncontradoException(ex.Message);
            }

            // La ubicación no existe o está inactiva.
            catch (SqlException ex) when (ex.Number == 51102)
            {
                throw new RecursoNoEncontradoException(ex.Message);
            }

            // El estado solicitado no existe o está inactivo.
            catch (SqlException ex) when (ex.Number == 51103)
            {
                throw new RecursoNoEncontradoException(ex.Message);
            }

            // El envío no tiene un evento activo para determinar
            // su estado actual.
            catch (SqlException ex) when (ex.Number == 51104)
            {
                throw new ConflictoException(ex.Message, ex);
            }

            // No hay estados activos configurados.
            // Se considera un problema de configuración del sistema.
            catch (SqlException ex) when (ex.Number == 51105)
            {
                throw new InvalidOperationException("No existen estados de envío activos configurados.", ex);
            }

            // El envío ya alcanzó su estado final.
            catch (SqlException ex) when (ex.Number == 51106)
            {
                throw new ConflictoException(ex.Message, ex);
            }

            // Se intenta retroceder de estado.
            catch (SqlException ex) when (ex.Number == 51107)
            {
                throw new ConflictoException(ex.Message, ex);
            }

            // Se intenta omitir un estado intermedio.
            catch (SqlException ex) when (ex.Number == 51108)
            {
                throw new ConflictoException(ex.Message, ex);
            }
        }
    }
}
