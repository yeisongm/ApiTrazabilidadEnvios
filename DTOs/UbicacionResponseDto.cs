namespace ApiTrazabilidadEnvios.DTOs
{
    public class UbicacionResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int TipoUbicacionId { get; set; }
        public string TipoUbicacion { get; set; } = string.Empty;
        public int CiudadUbicacionId { get; set; }
        public string CiudadUbicacion { get; set; } = string.Empty;
        public string DepartamentoUbicacion { get; set; } = string.Empty;
    }
}
