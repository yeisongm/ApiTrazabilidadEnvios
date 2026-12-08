using System.Data;
using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Models;
using Microsoft.Data.SqlClient;

namespace ApiTrazabilidadEnvios.Repositories
{
    public class DireccionRepository : IDireccionRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public DireccionRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Convierte los registros de SQL Server en objetos <see cref="Direccion"/>
        /// </summary>
        /// <param name="reader">El dato SQL reader posicionado en la fila para el mapeo.</param>
        /// <returns>El objeto <see cref="Direccion"/> mapeado.</returns>
        private static Direccion MapearDireccion(SqlDataReader reader)
        {
            return new Direccion
            {
                Id = reader.GetInt32("Id"),
                Descripcion = reader.GetString("Descripcion"),
                ClienteId = reader.GetInt32("ClienteId"),
                CiudadDestinoId = reader.GetInt32("CiudadDestinoId"),
                CiudadDestinoNombre = reader.GetString("CiudadDestino"),
                DepartamentoDestinoNombre = reader.GetString("DepartamentoDestino")
            };
        }

        // --------------------------------------------------
        // OBTENER LAS DIRECCIONES ACTIVAS DE UN CLIENTE
        // --------------------------------------------------
        /// <summary>
        /// Obtiene las direcciones activas asociadas a un cliente.
        /// </summary>
        /// <param name="clienteId">Identificador del cliente.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación asincrónica.</param>
        /// <returns>Una colección de solo lectura de direcciones activas ordenadas por identificador.</returns>
        public async Task<IReadOnlyList<Direccion>> ObtenerActivasPorClienteAsync(int clienteId,
            CancellationToken cancellationToken = default)
        {

            const string consulta = @"
                SELECT
	                Id,
	                Descripcion,
	                ClienteId,
	                CiudadDestinoId,
                    Estado,
	                CiudadDestino,
	                DepartamentoDestino
                FROM dbo.fn_Direccion_ConsultarActivasPorCliente(@ClienteId)
                ORDER BY Id;";


            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(consulta, connection);

            command.Parameters.Add("@ClienteId", SqlDbType.Int).Value = clienteId;

            List<Direccion> direcciones = new List<Direccion>();

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Direccion direccion = MapearDireccion(reader);
                direcciones.Add(direccion);
            }

            return direcciones;

        }


    }
}
