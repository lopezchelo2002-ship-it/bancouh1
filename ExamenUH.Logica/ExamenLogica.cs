using System;
using System.Collections.Generic;
using ExamenUH.Datos;
using ExamenUH.Entidades;

namespace ExamenUH.Logica
{
    public static class ExamenLogica
    {
        public const decimal NotaAprobatoria = 60m;

        // Empieza un examen nuevo o retoma el que el usuario tenia a medias.
        public static int Iniciar(int usuarioId)
        {
            return IntentoDatos.Iniciar(usuarioId, null);
        }

        public static ResumenIntento Resumen(int intentoId, int usuarioId)
        {
            return IntentoDatos.Resumen(intentoId, usuarioId);
        }

        public static PreguntaExamen ObtenerPregunta(int intentoId, int usuarioId, int orden)
        {
            if (orden < 1)
                throw new ReglaNegocioException("La pregunta solicitada no existe en este examen.");
            return IntentoDatos.ObtenerPregunta(intentoId, usuarioId, orden);
        }

        public static void GuardarRespuesta(int intentoId, int usuarioId, int preguntaId, int respuestaId)
        {
            IntentoDatos.GuardarRespuesta(intentoId, usuarioId, preguntaId, respuestaId);
        }

        // La nota se calcula AQUI (capa logica), no en la pagina ni en SQL.
        // Sin responder = incorrecta. Nota = aciertos / total * 100.
        public static decimal CalcularNota(List<DatoCalificacion> datos, out int aciertos)
        {
            aciertos = 0;
            if (datos == null || datos.Count == 0)
                return 0m;

            foreach (DatoCalificacion d in datos)
            {
                if (d.RespuestaElegidaID.HasValue && d.RespuestaCorrectaID.HasValue
                    && d.RespuestaElegidaID.Value == d.RespuestaCorrectaID.Value)
                    aciertos++;
            }
            return Math.Round(100m * aciertos / datos.Count, 2);
        }

        public static void Finalizar(int intentoId, int usuarioId)
        {
            List<DatoCalificacion> datos = IntentoDatos.ObtenerParaCalificar(intentoId, usuarioId);
            int aciertos;
            decimal nota = CalcularNota(datos, out aciertos);
            IntentoDatos.GuardarNota(intentoId, usuarioId, nota, aciertos);
        }

        public static ResultadoIntento ObtenerResultado(int intentoId, int usuarioId, bool esAdmin)
        {
            ResultadoIntento r = IntentoDatos.ObtenerResultado(intentoId, usuarioId, esAdmin);
            r.Aprobado = r.Nota >= NotaAprobatoria;
            return r;
        }

        public static List<IntentoHistorial> Historial(int usuarioId, bool esAdmin)
        {
            return IntentoDatos.Historial(usuarioId, esAdmin);
        }
    }
}
