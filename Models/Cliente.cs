namespace ApiTrazabilidadEnvios.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        // Al tener habilitado <Nullable>enable</Nullable> en el proyecto,
        // las propiedades de tipo string que no admiten valores nulos deben inicializarse.
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }
}
