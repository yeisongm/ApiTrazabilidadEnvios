using ApiTrazabilidadEnvios.Models;

namespace ApiTrazabilidadEnvios.Repositories
{
    public interface IClienteRepository
    {
        // Consultar todos los clientes activos.
        Task<IReadOnlyList<Cliente>> ObtenerTodosAsync(
            CancellationToken cancellationToken = default);

        // Consultar un cliente por su identificador.
        Task<Cliente?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        // Comprobar si una identificación ya está registrada.
        Task<bool> ExisteIdentificacionAsync(
            string identificacion,
            int? excluirId = null,
            CancellationToken cancellationToken = default);

        // Comprobar si un correo ya está registrado.
        Task<bool> ExisteCorreoAsync(
            string correo,
            int? excluirId = null,
            CancellationToken cancellationToken = default);

        // Registrar un cliente y devolver el ID generado.
        Task<int> CrearAsync(
            Cliente cliente,
            CancellationToken cancellationToken = default);

        // Actualizar la información de un cliente.
        Task<bool> ActualizarAsync(
            int id,
            Cliente cliente,
            CancellationToken cancellationToken = default);

        // Realizar el borrado lógico de un cliente.
        Task<bool> InactivarAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
