namespace ApiTrazabilidadEnvios.Models
{
    public class Direccion
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public int CiudadDestinoId { get; set; }
        public bool Estado { get; set; }

        // Datos descriptivos obtenidos mediante la función SQL.
        public string CiudadDestinoNombre { get; set; } = string.Empty;
        public string DepartamentoDestinoNombre { get; set; } = string.Empty;
    }
}
