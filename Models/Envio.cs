
namespace ApiTrazabilidadEnvios.Models
{
    public class Envio
    {
        public int Id { get; set; }
        public string NumeroGuia { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public decimal PesoKg { get; set; }
        public int RemitenteId { get; set; }
        public int DestinatarioId { get; set; }
        public int DireccionDestinoId { get; set; }
        public bool Estado { get; set; }
    }
}
