using System;
using System.Security.Cryptography;

namespace ExamenUH.Logica
{
    // Hash de claves con PBKDF2-HMAC-SHA256 (100000 iteraciones, sal aleatoria de 16 bytes).
    // Debe coincidir con los hashes de ejemplo que trae ExamenDB.sql.
    public static class Seguridad
    {
        private const int Iteraciones = 100000;
        public const int LongitudSal = 16;
        public const int LongitudHash = 32;

        public static byte[] GenerarSal()
        {
            byte[] sal = new byte[LongitudSal];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(sal);
            }
            return sal;
        }

        public static byte[] CalcularHash(string clave, byte[] sal)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(clave, sal, Iteraciones, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(LongitudHash);
            }
        }

        // Compara sin cortar en el primer byte distinto (evita ataques por tiempo).
        public static bool SonIguales(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;
            int diferencia = 0;
            for (int i = 0; i < a.Length; i++)
                diferencia |= a[i] ^ b[i];
            return diferencia == 0;
        }
    }
}
