using Microsoft.Data.SqlClient;

namespace ApiTrazabilidadEnvios.Data
{
    public class SqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("TrazabilidadEnvios")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión TrazabilidadEnvios.");
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
