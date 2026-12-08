namespace ApiTrazabilidadEnvios.Models
{
    public class Ubicacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int TipoUbicacionId { get; set; }
        public int CiudadUbicacionId { get; set; }
        public bool Estado { get; set; }

        // Datos descriptivos obtenidos mediante la función SQL.
        public string TipoUbicacionNombre { get; set; } = string.Empty;
        public string CiudadUbicacionNombre { get; set; } = string.Empty;
        // El nombre del departamento porque,
        // una ciudad puede tener el mismo nombre que otra ciudad de un departamento diferente.
        // Mostrar también el departamento facilita identificar correctamente la ubicación.
        public string DepartamentoUbicacionNombre { get; set; } = string.Empty;
    }
}
