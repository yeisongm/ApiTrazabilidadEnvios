using System.Security.Cryptography;

namespace ApiTrazabilidadEnvios.Services
{
    public sealed class NumeroGuiaGenerator : INumeroGuiaGenerator
    {
        private const string Prefijo = "ENV-";

        // 32 caracteres diferentes.
        private const string Alfabeto =
            "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

        private const int CantidadBytesAleatorios = 10;

        private const int CantidadCaracteres = 16;

        public string Generar()
        {
            // Generar 10 bytes aleatorios mediante el generador
            // criptográficamente seguro de .NET.
            byte[] bytesAleatorios = RandomNumberGenerator.GetBytes(CantidadBytesAleatorios);

            // Cada carácter Base32 representa 5 bits.
            Span<char> codigo = stackalloc char[CantidadCaracteres];

            uint buffer = 0;
            int bitsDisponibles = 0;
            int posicion = 0;

            foreach (byte valor in bytesAleatorios)
            {
                buffer = (buffer << 8) | valor;

                bitsDisponibles += 8;

                while (bitsDisponibles >= 5)
                {
                    bitsDisponibles -= 5;

                    int indice = (int)((buffer >> bitsDisponibles) & 0x1Fu);

                    codigo[posicion++] = Alfabeto[indice];
                }
            }

            if (posicion != CantidadCaracteres)
            {
                throw new InvalidOperationException(
                    "No se pudo generar correctamente el número de guía.");
            }

            return Prefijo + new string(codigo);
        }
    }
}
