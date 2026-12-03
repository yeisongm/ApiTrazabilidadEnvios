using System.ComponentModel.DataAnnotations;

namespace ApiTrazabilidadEnvios.DTOs
{
    public class ClienteUpdateDto
    {
        [Required(ErrorMessage = "La identificación es obligatoria.")]
        [StringLength(20, ErrorMessage = "La identificación no puede superar los 20 caracteres.")]
        public string Identificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        [StringLength(254)]
        public string? Correo { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }
    }
}
