namespace ApiTrazabilidadEnvios.Models
{
    public class Ubicacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public TipoUbicacion TipoUbicacion { get; set; }
        public Ciudad CiudadUbicacion { get; set; }
        public bool Estado { get; set; }
    }
}
