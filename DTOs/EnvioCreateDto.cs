using System.ComponentModel.DataAnnotations;

namespace ApiTrazabilidadEnvios.DTOs
{
    public class EnvioCreateDto
    {
        [Range(
            typeof(decimal),
            "0.01",
            "99999999.99",
            ErrorMessage = "El peso debe ser mayor que cero y no superar 99.999.999,99 kg.",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        public decimal PesoKg { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un remitente válido.")]
        public int RemitenteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un destinatario válido.")]
        public int DestinatarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una dirección de destino válida.")]
        public int DireccionDestinoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una ubicación inicial válida.")]
        public int UbicacionInicialId { get; set; }
    }
}
