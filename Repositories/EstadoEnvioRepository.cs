using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Models;
using Microsoft.Data.SqlClient;

namespace ApiTrazabilidadEnvios.Repositories
{
    public class EstadoEnvioRepository : IEstadoEnvioRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public EstadoEnvioRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // --------------------------------------------------
        // OBTENER TODOS LOS ESTADOS DE ENVÍO ACTIVOS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todos los estados de envío activos.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de estados activos ordenados por su secuencia.</returns>
        public async Task<IReadOnlyList<EstadoEnvio>> ObtenerTodosActivosAsync(
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
                SELECT
                    Id,
                    Nombre,
                    Orden,
                    Estado
                FROM dbo.fn_EstadoEnvio_ConsultarActivos()
                ORDER BY Orden ASC, Id ASC;";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            List<EstadoEnvio> estados = new List<EstadoEnvio>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                EstadoEnvio estado = MapearEstadoEnvio(reader);
                estados.Add(estado);
            }

            return estados;
        }

        // --------------------------------------------------
        // MAPEAR ESTADO DE ENVÍO
        // --------------------------------------------------
        /// <summary>
        /// Convierte un registro del SqlDataReader en un modelo EstadoEnvio.
        /// </summary>
        /// <param name="reader">Lector de resultados de SQL Server.</param>
        /// <returns>Objeto de tipo EstadoEnvio.</returns>
        private static EstadoEnvio MapearEstadoEnvio(SqlDataReader reader)
        {
            int ordinalId = reader.GetOrdinal("Id");
            int ordinalNombre = reader.GetOrdinal("Nombre");
            int ordinalOrden = reader.GetOrdinal("Orden");
            int ordinalEstado = reader.GetOrdinal("Estado");

            return new EstadoEnvio
            {
                Id = reader.GetInt32(ordinalId),
                Nombre = reader.GetString(ordinalNombre),
                Orden = reader.GetByte(ordinalOrden),
                Estado = reader.GetBoolean(ordinalEstado)
            };
        }
    }
}
