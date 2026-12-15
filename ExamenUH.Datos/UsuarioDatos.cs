using System.Collections.Generic;
using ExamenUH.Entidades;
using static ExamenUH.Datos.AccesoSql;

namespace ExamenUH.Datos
{
    public static class UsuarioDatos
    {
        public static List<Usuario> Listar()
        {
            return Consultar("dbo.usp_Usuario_Consultar",
                dr => new Usuario
                {
                    UsuarioID = (int)dr["UsuarioID"],
                    PersonaID = (int)dr["PersonaID"],
                    RolID = (int)dr["RolID"],
                    Correo = (string)dr["Correo"],
                    Activo = (bool)dr["Activo"],
                    Nombre = (string)dr["Nombre"],
                    Apellido = (string)dr["Apellido"],
                    NombreRol = (string)dr["NombreRol"]
                },
                P("@UsuarioID", null));
        }

        public static int Crear(int personaId, int rolId, string correo, byte[] hash, byte[] salt)
        {
            return Escalar("dbo.usp_Usuario_Crear",
                P("@PersonaID", personaId), P("@RolID", rolId), P("@Correo", correo),
                P("@ClaveHash", hash), P("@ClaveSalt", salt));
        }

        public static int Modificar(Usuario u)
        {
            return Escalar("dbo.usp_Usuario_Modificar",
                P("@UsuarioID", u.UsuarioID), P("@PersonaID", u.PersonaID), P("@RolID", u.RolID),
                P("@Correo", u.Correo), P("@Activo", u.Activo));
        }

        public static int CambiarClave(int usuarioId, byte[] hash, byte[] salt)
        {
            return Escalar("dbo.usp_Usuario_CambiarClave",
                P("@UsuarioID", usuarioId), P("@ClaveHash", hash), P("@ClaveSalt", salt));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Usuario_Borrar", P("@UsuarioID", id)); }

        // Devuelve null si el correo no existe.
        public static UsuarioLogin ObtenerParaLogin(string correo)
        {
            List<UsuarioLogin> lista = Consultar("dbo.usp_Usuario_ObtenerParaLogin",
                dr => new UsuarioLogin
                {
                    UsuarioID = (int)dr["UsuarioID"],
                    RolID = (int)dr["RolID"],
                    NombreRol = (string)dr["NombreRol"],
                    Activo = (bool)dr["Activo"],
                    ClaveHash = (byte[])dr["ClaveHash"],
                    ClaveSalt = (byte[])dr["ClaveSalt"],
                    NombreCompleto = (string)dr["NombreCompleto"]
                },
                P("@Correo", correo));
            return lista.Count == 0 ? null : lista[0];
        }
    }
}
