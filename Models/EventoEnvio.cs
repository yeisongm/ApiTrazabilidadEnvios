namespace ApiTrazabilidadEnvios.Models
{
    public class EventoEnvio
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public Envio Envio { get; set; }
        public Ubicacion Ubicacion { get; set; }
        public EstadoEnvio EstadoEnvio { get; set; }
        public bool Estado { get; set; }
    }
}
