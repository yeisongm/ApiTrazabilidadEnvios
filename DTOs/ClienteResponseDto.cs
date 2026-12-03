namespace ApiTrazabilidadEnvios.DTOs
{
    public class ClienteResponseDto
    {
        public int Id { get; set; }

        public string Identificacion { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string? Correo { get; set; }

        public string? Telefono { get; set; }
    }
}
