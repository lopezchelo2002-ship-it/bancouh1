using System.Collections.Generic;
using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    public static class RolesLogica
    {
        public static List<Rol> Listar() { return RolesDatos.Listar(); }

        public static void Guardar(Rol r)
        {
            r.Nombre = Validador.Texto(r.Nombre, "Nombre", 3, 50);
            if (r.RolID == 0) RolesDatos.Crear(r); else RolesDatos.Modificar(r);
        }

        public static void Borrar(int id) { RolesDatos.Borrar(id); }
    }

    public static class TipoLogica
    {
        public static List<Tipo> Listar() { return TipoDatos.Listar(); }

        public static void Guardar(Tipo t)
        {
            t.Nombre = Validador.Texto(t.Nombre, "Nombre", 3, 80);
            if (t.TipoID == 0) TipoDatos.Crear(t); else TipoDatos.Modificar(t);
        }

        public static void Borrar(int id) { TipoDatos.Borrar(id); }
    }

    public static class PersonaLogica
    {
        public static List<Persona> Listar() { return PersonaDatos.Listar(); }

        public static void Guardar(Persona p)
        {
            p.Nombre = Validador.Texto(p.Nombre, "Nombre", 2, 100);
            p.Apellido = Validador.Texto(p.Apellido, "Apellido", 2, 100);
            p.Telefono = Validador.TelefonoOpcional(p.Telefono);
            if (p.PersonaID == 0) PersonaDatos.Crear(p); else PersonaDatos.Modificar(p);
        }

        public static void Borrar(int id) { PersonaDatos.Borrar(id); }
    }
}
