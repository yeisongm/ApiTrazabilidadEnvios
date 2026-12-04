namespace ApiTrazabilidadEnvios.Models
{
    public class EventoEnvio
    {
        public int Id { get; set; }
        public int EnvioId { get; set; }
        public int UbicacionId { get; set; }
        public int EstadoEnvioId { get; set; }
        public DateTime FechaHora { get; set; }
        public bool Estado { get; set; }

        // Datos descriptivos obtenidos mediante JOIN.
        // No son columnas de la tabla EventoEnvio.

        public string EstadoEnvioNombre { get; set; } = string.Empty;
        public string UbicacionNombre { get; set; } = string.Empty;
        public string CiudadNombre { get; set; } = string.Empty;
    }
}
