using System.Collections.Generic;
using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    public static class UsuarioLogica
    {
        public static List<Usuario> Listar() { return UsuarioDatos.Listar(); }

        // Crear: la clave es obligatoria y se guarda como hash.
        public static void Crear(Usuario u, string clave)
        {
            Validador.Id(u.PersonaID, "una persona");
            Validador.Id(u.RolID, "un rol");
            u.Correo = Validador.Correo(u.Correo);
            Validador.Clave(clave);

            byte[] sal = Seguridad.GenerarSal();
            byte[] hash = Seguridad.CalcularHash(clave, sal);
            UsuarioDatos.Crear(u.PersonaID, u.RolID, u.Correo, hash, sal);
        }

        // Modificar: si 'claveNueva' viene vacia no se toca la clave.
        public static void Modificar(Usuario u, string claveNueva)
        {
            Validador.Id(u.UsuarioID, "un usuario");
            Validador.Id(u.PersonaID, "una persona");
            Validador.Id(u.RolID, "un rol");
            u.Correo = Validador.Correo(u.Correo);

            bool cambiaClave = !string.IsNullOrEmpty(claveNueva);
            if (cambiaClave)
                Validador.Clave(claveNueva);

            UsuarioDatos.Modificar(u);

            if (cambiaClave)
            {
                byte[] sal = Seguridad.GenerarSal();
                UsuarioDatos.CambiarClave(u.UsuarioID, Seguridad.CalcularHash(claveNueva, sal), sal);
            }
        }

        // Un administrador no puede borrarse a si mismo (se quedaria sin acceso).
        public static void Borrar(int usuarioId, int usuarioActualId)
        {
            if (usuarioId == usuarioActualId)
                throw new ReglaNegocioException("No puede borrar su propio usuario.");
            UsuarioDatos.Borrar(usuarioId);
        }
    }
}
