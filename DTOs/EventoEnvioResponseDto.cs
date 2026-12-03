namespace ApiTrazabilidadEnvios.DTOs
{
    public class EventoEnvioResponseDto
    {
        public int Id { get; set; }
        public int EnvioId { get; set; }
        public int EstadoEnvioId { get; set; }
        public string EstadoEnvio { get; set; } = string.Empty;
        public int UbicacionId { get; set; }
        public string Ubicacion { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
    }
}
