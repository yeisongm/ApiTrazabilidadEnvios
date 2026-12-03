namespace ApiTrazabilidadEnvios.Exceptions
{
    public class ConflictoException: Exception
    {
        public ConflictoException(string message) : base(message)
        {
        }

        public ConflictoException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
