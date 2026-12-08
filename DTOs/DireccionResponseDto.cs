namespace ApiTrazabilidadEnvios.DTOs
{
    public class DireccionResponseDto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public int CiudadDestinoId { get; set; }
        public string CiudadDestino { get; set; } = string.Empty;
        public string DepartamentoDestino { get; set; } = string.Empty;
    }
}
