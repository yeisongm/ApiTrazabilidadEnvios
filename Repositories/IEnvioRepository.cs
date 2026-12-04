using ApiTrazabilidadEnvios.Models;

namespace ApiTrazabilidadEnvios.Repositories
{
    public interface IEnvioRepository
    {
        Task<bool> ExisteNumeroGuiaAsync(
            string numeroGuia,
            CancellationToken cancellationToken = default);

        Task<bool> ExisteClienteActivoAsync(
            int clienteId,
            CancellationToken cancellationToken = default);

        Task<bool> ExisteDireccionActivaParaClienteAsync(
            int direccionDestinoId,
            int destinatarioId,
            CancellationToken cancellationToken = default);

        Task<bool> ExisteUbicacionActivaAsync(
            int ubicacionId,
            CancellationToken cancellationToken = default);

        Task<int> CrearAsync(
            Models.Envio envio,
            int ubicacionInicialId,
            CancellationToken cancellationToken = default);

        Task<Envio?> ObtenerPorIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<EventoEnvio>> ObtenerHistorialEventosAsync(
            int envioId,
            CancellationToken cancellationToken = default);
    }
}
