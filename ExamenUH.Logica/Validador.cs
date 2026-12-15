using System.Text.RegularExpressions;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    // Reglas de validacion compartidas. Lanzan ReglaNegocioException con un mensaje claro.
    internal static class Validador
    {
        private static readonly Regex CorreoValido =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex TelefonoValido =
            new Regex(@"^[0-9+\-\s]{7,20}$", RegexOptions.Compiled);

        public static string Texto(string valor, string campo, int minimo, int maximo)
        {
            string v = (valor ?? "").Trim();
            if (v.Length == 0)
                throw new ReglaNegocioException("El campo " + campo + " es obligatorio.");
            if (v.Length < minimo)
                throw new ReglaNegocioException("El campo " + campo + " debe tener al menos " + minimo + " caracteres.");
            if (v.Length > maximo)
                throw new ReglaNegocioException("El campo " + campo + " no puede pasar de " + maximo + " caracteres.");
            return v;
        }

        public static string Correo(string valor)
        {
            string v = Texto(valor, "Correo", 5, 100);
            if (!CorreoValido.IsMatch(v))
                throw new ReglaNegocioException("El correo no tiene un formato valido.");
            return v.ToLowerInvariant();
        }

        public static string TelefonoOpcional(string valor)
        {
            string v = (valor ?? "").Trim();
            if (v.Length == 0)
                return null;
            if (!TelefonoValido.IsMatch(v))
                throw new ReglaNegocioException("El telefono solo puede tener numeros, +, - y espacios (7 a 20 caracteres).");
            return v;
        }

        public static void Clave(string clave)
        {
            if (string.IsNullOrEmpty(clave) || clave.Length < 8)
                throw new ReglaNegocioException("La clave debe tener al menos 8 caracteres.");
            if (clave.Length > 64)
                throw new ReglaNegocioException("La clave no puede pasar de 64 caracteres.");
            bool letra = false, numero = false;
            foreach (char c in clave)
            {
                if (char.IsLetter(c)) letra = true;
                if (char.IsDigit(c)) numero = true;
            }
            if (!letra || !numero)
                throw new ReglaNegocioException("La clave debe tener al menos una letra y un numero.");
        }

        public static void Id(int valor, string campo)
        {
            if (valor <= 0)
                throw new ReglaNegocioException("Debe seleccionar " + campo + ".");
        }
    }
}
