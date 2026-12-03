namespace ApiTrazabilidadEnvios.Models
{
    public class Ciudad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public Departamento Departamento { get; set; }
        public bool Estado { get; set; }
    }
}
