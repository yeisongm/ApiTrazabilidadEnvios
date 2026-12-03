using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using ApiTrazabilidadEnvios.Exceptions;

namespace ApiTrazabilidadEnvios.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public ClienteRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Convierte los registros de SQL Server en objetos <see cref="Cliente"/>
        /// </summary>
        /// <param name="reader">El dato SQL reader posicionado en la fila para el mapeo.</param>
        /// <returns>Un <see cref="Cliente"/> con los valores de la fila actual.</returns>
        private static Cliente MapearCliente(SqlDataReader reader)
        {
            return new Cliente
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),

                Identificacion = reader.GetString(
                    reader.GetOrdinal("Identificacion")),

                Nombre = reader.GetString(
                    reader.GetOrdinal("Nombre")),

                Apellido = reader.GetString(
                    reader.GetOrdinal("Apellido")),

                Correo = reader.IsDBNull(reader.GetOrdinal("Correo"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Correo")),

                Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Telefono")),

                Estado = reader.GetBoolean(
                    reader.GetOrdinal("Estado"))
            };
        }

        #region Consultas
        /// <summary>
        /// Obtiene todos los clientes activos.
        /// </summary>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns>Una lista de solo lectura con los clientes activos.</returns>
        public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(CancellationToken cancellationToken = default)
        {
            const string sql = @"
                                SELECT *
                                FROM dbo.fn_Cliente_ConsultarActivos(@Id)
                                ORDER BY Id;
                                ";

            var clientes = new List<Cliente>();

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                clientes.Add(MapearCliente(reader));
            }

            return clientes;
        }

        /// <summary>
        /// Obtiene un cliente activo por su identificador.
        /// </summary>
        /// <remarks>La consulta se ejecuta mediante la función dbo.fn_Cliente_ConsultarActivos.</remarks>
        /// <param name="id">Identificador del cliente.</param>
        /// <param name="cancellationToken">Token para observar la solicitud de cancelación.</param>
        /// <returns>El cliente encontrado, o null si no existe un cliente activo con el identificador especificado.</returns>
        public async Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            const string sql = @"
                                SELECT *
                                FROM dbo.fn_Cliente_ConsultarActivos(@Id);
                                ";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return MapearCliente(reader);
        }

        /// <summary>
        /// Determina si existe un cliente con la identificación especificada.
        /// </summary>
        /// <param name="identificacion">Identificación del cliente que se desea comprobar.</param>
        /// <param name="excluirId">Identificador opcional del cliente que se debe excluir de la comprobación.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns><see langword="true"/> si existe un cliente con la identificación especificada; de lo contrario, <see langword="false"/>.</returns>
        public async Task<bool> ExisteIdentificacionAsync(
        string identificacion,
        int? excluirId = null,
        CancellationToken cancellationToken = default)
        {
            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.Cliente
                        WHERE Identificacion = @Identificacion
                          AND (@ExcluirId IS NULL OR Id <> @ExcluirId)
                    )
                    THEN 1 ELSE 0 END
                AS BIT);
                ";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Identificacion", SqlDbType.NVarChar, 20)
                .Value = identificacion;

            command.Parameters.Add("@ExcluirId", SqlDbType.Int).Value =
                (object?)excluirId ?? DBNull.Value;

            var resultado = await command.ExecuteScalarAsync(cancellationToken);

            return resultado is bool existe && existe;
        }

        /// <summary>
        /// Determina si existe un cliente con la dirección de correo electrónico especificada.
        /// </summary>
        /// <remarks>La búsqueda compara la dirección de correo electrónico contra el valor almacenado en la base de datos.</remarks>
        /// <param name="correo">La dirección de correo electrónico a buscar.</param>
        /// <param name="excluirId">La identificador del cliente a excluir de la búsqueda, o null para incluir todos los clientes.</param>
        /// <param name="cancellationToken">El token que puede ser utilizado para cancelar la operación.</param>
        /// <returns>true if a matching client exists; otherwise, false.</returns>
        public async Task<bool> ExisteCorreoAsync(
            string correo,
            int? excluirId = null,
            CancellationToken cancellationToken = default)
        {
            const string sql = @"
                SELECT CAST(
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.Cliente
                        WHERE Correo = @Correo
                          AND (@ExcluirId IS NULL OR Id <> @ExcluirId)
                    )
                    THEN 1 ELSE 0 END
                AS BIT);
                ";

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Correo", SqlDbType.NVarChar, 254).Value = correo;

            command.Parameters.Add("@ExcluirId", SqlDbType.Int).Value =
                (object?)excluirId ?? DBNull.Value;

            var resultado = await command.ExecuteScalarAsync(cancellationToken);

            return resultado is bool existe && existe;
        }
        #endregion

        #region Comandos
        /// <summary>
        /// Crea un cliente y devuelve el identificador del cliente generado.
        /// </summary>
        /// <param name="cliente">La información del cliente a crear.</param>
        /// <param name="cancellationToken">El token que puede ser utilizado para cancelar la operación.</param>
        /// <returns> Un task que representa la operación asincrónica. El resultado de la tarea contiene el identificador del cliente generado.</returns>
        public async Task<int> CrearAsync(Cliente cliente, CancellationToken cancellationToken = default)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(
                "dbo.usp_Cliente_Crear",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@Identificacion", SqlDbType.NVarChar, 20)
                .Value = cliente.Identificacion;

            command.Parameters.Add(
                "@Nombre", SqlDbType.NVarChar, 100)
                .Value = cliente.Nombre;

            command.Parameters.Add(
                "@Apellido", SqlDbType.NVarChar, 100)
                .Value = cliente.Apellido;

            command.Parameters.Add(
                "@Correo", SqlDbType.NVarChar, 254)
                .Value = (object?)cliente.Correo ?? DBNull.Value;

            command.Parameters.Add(
                "@Telefono", SqlDbType.NVarChar, 20)
                .Value = (object?)cliente.Telefono ?? DBNull.Value;

            try
            {
                object? resultado = await command.ExecuteScalarAsync(cancellationToken);

                if (resultado is null || resultado == DBNull.Value)
                {
                    throw new InvalidOperationException("No se recibió el identificador del cliente creado.");
                }

                return Convert.ToInt32(resultado);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new ConflictoException(
                    "Ya existe un cliente con la identificación o el correo electrónico indicado.",
                    ex);
            }
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <param name="cliente">Datos actualizados del cliente.</param>
        /// <param name="cancellationToken">Token que permite cancelar la operación.</param>
        /// <returns><see langword="true"/> si el cliente se actualizó; de lo contrario, <see langword="false"/>.</returns>
        public async Task<bool> ActualizarAsync(int id, Cliente cliente, CancellationToken cancellationToken = default)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(
                "dbo.usp_Cliente_Actualizar",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            command.Parameters.Add(
                "@Identificacion", SqlDbType.NVarChar, 20)
                .Value = cliente.Identificacion;

            command.Parameters.Add(
                "@Nombre", SqlDbType.NVarChar, 100)
                .Value = cliente.Nombre;

            command.Parameters.Add(
                "@Apellido", SqlDbType.NVarChar, 100)
                .Value = cliente.Apellido;

            command.Parameters.Add(
                "@Correo", SqlDbType.NVarChar, 254)
                .Value = (object?)cliente.Correo ?? DBNull.Value;

            command.Parameters.Add(
                "@Telefono", SqlDbType.NVarChar, 20)
                .Value = (object?)cliente.Telefono ?? DBNull.Value;

            try
            {
                object? resultado = await command.ExecuteScalarAsync(
                    cancellationToken);

                return resultado is not null && resultado != DBNull.Value;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new ConflictoException(
                    "Ya existe otro cliente con la identificación o el correo electrónico indicado.",
                    ex);
            }
        }

        /// <summary>
        /// Inactivar el cliente con el identificador especificado.
        /// </summary>
        /// <param name="id">El identificador del cliente a inactivar.</param>
        /// <param name="cancellationToken">Un token que permite cancelar la operación.</param>
        /// <returns><see langword="true"/> cuando el cliente se inactiva; de lo contrario, <see langword="false"/>.</returns>
        public async Task<bool> InactivarAsync(int id, CancellationToken cancellationToken = default)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(
                "dbo.usp_Cliente_Inactivar",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            var resultado = await command.ExecuteScalarAsync(cancellationToken);

            return resultado is not null && resultado != DBNull.Value;
        }

        #endregion
    }
}
