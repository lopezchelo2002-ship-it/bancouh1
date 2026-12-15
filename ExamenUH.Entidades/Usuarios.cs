namespace ExamenUH.Entidades
{
    // Usuario tal como se muestra en las pantallas de administracion (sin hash ni sal).
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public int PersonaID { get; set; }
        public int RolID { get; set; }
        public string Correo { get; set; }
        public bool Activo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NombreRol { get; set; }

        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }
    }

    // Datos que la capa de datos entrega a la logica SOLO para validar el login.
    public class UsuarioLogin
    {
        public int UsuarioID { get; set; }
        public int RolID { get; set; }
        public string NombreRol { get; set; }
        public bool Activo { get; set; }
        public byte[] ClaveHash { get; set; }
        public byte[] ClaveSalt { get; set; }
        public string NombreCompleto { get; set; }
    }

    // Lo unico que se guarda en Session despues del login. Nunca incluye la clave.
    public class SesionUsuario
    {
        public int UsuarioID { get; set; }
        public int RolID { get; set; }
        public string NombreRol { get; set; }
        public string NombreCompleto { get; set; }

        public bool EsAdmin
        {
            get { return NombreRol == "Administrador"; }
        }
    }
}
