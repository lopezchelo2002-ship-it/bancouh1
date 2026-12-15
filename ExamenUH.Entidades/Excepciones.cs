using System;

namespace ExamenUH.Entidades
{
    // Error "esperado" (validacion o regla del negocio). Su mensaje SI se puede mostrar al usuario.
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }

    // Error tecnico (SQL caido, etc.). Su mensaje NO se muestra al usuario.
    public class ErrorDatosException : Exception
    {
        public ErrorDatosException(string mensaje, Exception interna) : base(mensaje, interna) { }
    }
}
