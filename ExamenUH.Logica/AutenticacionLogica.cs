using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    public static class AutenticacionLogica
    {
        // Sal y hash de relleno para gastar el mismo tiempo cuando el correo no existe
        // (asi no se puede adivinar que correos estan registrados midiendo la demora).
        private static readonly byte[] SalFalsa = new byte[Seguridad.LongitudSal];

        // Devuelve null si algo falla. El motivo NO se informa (mensaje generico en la pantalla).
        public static SesionUsuario IniciarSesion(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(clave))
                return null;
            if (correo.Length > 100 || clave.Length > 64)
                return null;

            UsuarioLogin u = UsuarioDatos.ObtenerParaLogin(correo.Trim().ToLowerInvariant());

            if (u == null)
            {
                Seguridad.CalcularHash(clave, SalFalsa);
                return null;
            }

            byte[] calculado = Seguridad.CalcularHash(clave, u.ClaveSalt);
            if (!Seguridad.SonIguales(calculado, u.ClaveHash) || !u.Activo)
                return null;

            return new SesionUsuario
            {
                UsuarioID = u.UsuarioID,
                RolID = u.RolID,
                NombreRol = u.NombreRol,
                NombreCompleto = u.NombreCompleto
            };
        }
    }
}
