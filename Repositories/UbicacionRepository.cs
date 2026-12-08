using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ApiTrazabilidadEnvios.Repositories
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public UbicacionRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // --------------------------------------------------
        // OBTENER TODAS LAS UBICACIONES ACTIVAS
        // --------------------------------------------------
        /// <summary>
        /// Obtiene todas las ubicaciones activas.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de ubicaciones activas ordenadas por identificador.</returns>
        public async Task<IReadOnlyList<Ubicacion>> ObtenerTodasActivasAsync(
            CancellationToken cancellationToken = default)
        {
            const string consulta = @"
            SELECT
                Id,
                Nombre,
                TipoUbicacionId,
                CiudadUbicacionId,
                Estado,
                TipoUbicacionNombre,
                CiudadUbicacionNombre,
                DepartamentoUbicacionNombre
            FROM dbo.fn_Ubicacion_ConsultarActivas()
            ORDER BY Id;";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            List<Ubicacion> ubicaciones = new List<Ubicacion>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Ubicacion ubicacion = MapearUbicacion(reader);
                ubicaciones.Add(ubicacion);
            }

            return ubicaciones;
        }

        /// <summary>
        /// Asigna los datos de la fila actual a una instancia de Ubicacion.
        /// </summary>
        /// <param name="reader">Origen de datos que contiene la fila de ubicación que se asignará.</param>
        /// <returns>Una instancia de Ubicacion con los valores obtenidos del lector.</returns>
        private static Ubicacion MapearUbicacion(SqlDataReader reader)
        {
            return new Ubicacion
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                TipoUbicacionId = reader.GetInt32(reader.GetOrdinal("TipoUbicacionId")),
                CiudadUbicacionId = reader.GetInt32(reader.GetOrdinal("CiudadUbicacionId")),
                Estado = reader.GetBoolean(reader.GetOrdinal("Estado")),

                TipoUbicacionNombre = reader.GetString(reader.GetOrdinal("TipoUbicacionNombre")),
                CiudadUbicacionNombre = reader.GetString(reader.GetOrdinal("CiudadUbicacionNombre")),
                DepartamentoUbicacionNombre = reader.GetString(reader.GetOrdinal("DepartamentoUbicacionNombre"))
            };
        }

    }
}
