namespace ApiTrazabilidadEnvios.Models
{
    public class Direccion
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public Cliente Cliente { get; set; }
        public Ciudad Ciudad { get; set; }
        public bool Estado { get; set; }
    }
}
