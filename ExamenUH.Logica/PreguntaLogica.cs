using System.Collections.Generic;
using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    public static class PreguntaLogica
    {
        public static List<Pregunta> Listar() { return PreguntaDatos.Listar(); }

        public static void Guardar(Pregunta p)
        {
            Validador.Id(p.TipoID, "un tipo");
            p.Enunciado = Validador.Texto(p.Enunciado, "Enunciado", 10, 500);
            if (p.PreguntaID == 0) PreguntaDatos.Crear(p); else PreguntaDatos.Modificar(p);
        }

        public static void Borrar(int id) { PreguntaDatos.Borrar(id); }

        public static List<Respuesta> ListarRespuestas(int preguntaId)
        {
            return RespuestaDatos.Listar(preguntaId);
        }

        public static void GuardarRespuesta(Respuesta r)
        {
            Validador.Id(r.PreguntaID, "una pregunta");
            r.Texto = Validador.Texto(r.Texto, "Texto de la opcion", 1, 300);
            if (r.RespuestaID == 0) RespuestaDatos.Crear(r); else RespuestaDatos.Modificar(r);
        }

        public static void BorrarRespuesta(int id) { RespuestaDatos.Borrar(id); }

        // Mensaje de ayuda: una pregunta solo entra al examen si tiene 2+ opciones y 1 correcta.
        public static string EstadoPregunta(List<Respuesta> respuestas)
        {
            int correctas = 0;
            foreach (Respuesta r in respuestas)
                if (r.EsCorrecta) correctas++;
            if (respuestas.Count < 2)
                return "Faltan opciones: se necesitan al menos 2 para que entre al examen.";
            if (correctas == 0)
                return "Falta marcar la opcion correcta.";
            return "Lista para el examen.";
        }
    }
}
