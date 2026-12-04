using System.ComponentModel.DataAnnotations;

namespace ApiTrazabilidadEnvios.DTOs
{
    public class EventoEnvioCreateDto
    {
        [Range(1, int.MaxValue,
        ErrorMessage = "Debe seleccionar una ubicación válida.")]
        public int UbicacionId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un estado de envío válido.")]
        public int EstadoEnvioId { get; set; }
    }
}
