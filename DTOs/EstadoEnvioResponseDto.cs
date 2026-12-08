namespace ApiTrazabilidadEnvios.DTOs
{
    public class EstadoEnvioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Orden { get; set; }
    }
}
