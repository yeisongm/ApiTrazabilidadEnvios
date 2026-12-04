namespace ApiTrazabilidadEnvios.Repositories
{
    public interface IEventoEnvioRepository
    {
        Task<int> RegistrarAsync(
            int envioId,
            int ubicacionId,
            int estadoEnvioId,
            CancellationToken cancellationToken = default);
    }
}
