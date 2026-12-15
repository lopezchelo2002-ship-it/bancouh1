using System.Collections.Generic;
using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    // Numeros que se muestran en la pantalla de inicio.
    public class ResumenInicio
    {
        public int Intentos { get; set; }
        public decimal? MejorNota { get; set; }
        public decimal? UltimaNota { get; set; }
        public int Preguntas { get; set; }
        public int Usuarios { get; set; }
        public bool TieneExamenEnCurso { get; set; }
    }

    public static class InicioLogica
    {
        public static ResumenInicio Obtener(SesionUsuario s)
        {
            ResumenInicio r = new ResumenInicio();
            List<IntentoHistorial> historial = IntentoDatos.Historial(s.UsuarioID, s.EsAdmin);

            foreach (IntentoHistorial h in historial)
            {
                if (h.Estado == "EnCurso" && h.UsuarioID == s.UsuarioID)
                    r.TieneExamenEnCurso = true;
            }

            // Para los numeros personales se usan solo los intentos del propio usuario.
            decimal? mejor = null;
            decimal? ultima = null;
            int propios = 0;
            foreach (IntentoHistorial h in historial)   // viene ordenado del mas nuevo al mas viejo
            {
                if (h.UsuarioID != s.UsuarioID || !h.Finalizado)
                    continue;
                propios++;
                if (ultima == null) ultima = h.Nota;
                if (mejor == null || h.Nota > mejor) mejor = h.Nota;
            }
            r.Intentos = s.EsAdmin ? historial.Count : propios;
            r.MejorNota = mejor;
            r.UltimaNota = ultima;

            if (s.EsAdmin)
            {
                r.Preguntas = PreguntaDatos.Listar().Count;
                r.Usuarios = UsuarioDatos.Listar().Count;
            }
            return r;
        }
    }
}
