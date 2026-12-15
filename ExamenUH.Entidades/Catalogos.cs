namespace ExamenUH.Entidades
{
    public class Rol
    {
        public int RolID { get; set; }
        public string Nombre { get; set; }
    }

    public class Tipo
    {
        public int TipoID { get; set; }
        public string Nombre { get; set; }
    }

    public class Persona
    {
        public int PersonaID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }

        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }
    }
}
