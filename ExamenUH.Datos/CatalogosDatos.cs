using System.Collections.Generic;
using ExamenUH.Entidades;
using static ExamenUH.Datos.AccesoSql;

namespace ExamenUH.Datos
{
    public static class RolesDatos
    {
        public static List<Rol> Listar()
        {
            return Consultar("dbo.usp_Roles_Consultar",
                dr => new Rol { RolID = (int)dr["RolID"], Nombre = (string)dr["Nombre"] },
                P("@RolID", null));
        }

        public static int Crear(Rol r) { return Escalar("dbo.usp_Roles_Crear", P("@Nombre", r.Nombre)); }

        public static int Modificar(Rol r)
        {
            return Escalar("dbo.usp_Roles_Modificar", P("@RolID", r.RolID), P("@Nombre", r.Nombre));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Roles_Borrar", P("@RolID", id)); }
    }

    public static class TipoDatos
    {
        public static List<Tipo> Listar()
        {
            return Consultar("dbo.usp_Tipo_Consultar",
                dr => new Tipo { TipoID = (int)dr["TipoID"], Nombre = (string)dr["Nombre"] },
                P("@TipoID", null));
        }

        public static int Crear(Tipo t) { return Escalar("dbo.usp_Tipo_Crear", P("@Nombre", t.Nombre)); }

        public static int Modificar(Tipo t)
        {
            return Escalar("dbo.usp_Tipo_Modificar", P("@TipoID", t.TipoID), P("@Nombre", t.Nombre));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Tipo_Borrar", P("@TipoID", id)); }
    }

    public static class PersonaDatos
    {
        public static List<Persona> Listar()
        {
            return Consultar("dbo.usp_Persona_Consultar",
                dr => new Persona
                {
                    PersonaID = (int)dr["PersonaID"],
                    Nombre = (string)dr["Nombre"],
                    Apellido = (string)dr["Apellido"],
                    Telefono = dr["Telefono"] == System.DBNull.Value ? "" : (string)dr["Telefono"]
                },
                P("@PersonaID", null));
        }

        public static int Crear(Persona p)
        {
            return Escalar("dbo.usp_Persona_Crear",
                P("@Nombre", p.Nombre), P("@Apellido", p.Apellido), P("@Telefono", p.Telefono));
        }

        public static int Modificar(Persona p)
        {
            return Escalar("dbo.usp_Persona_Modificar",
                P("@PersonaID", p.PersonaID), P("@Nombre", p.Nombre),
                P("@Apellido", p.Apellido), P("@Telefono", p.Telefono));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Persona_Borrar", P("@PersonaID", id)); }
    }
}
