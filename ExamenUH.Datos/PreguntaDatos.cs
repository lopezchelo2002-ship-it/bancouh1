using System.Collections.Generic;
using ExamenUH.Entidades;
using static ExamenUH.Datos.AccesoSql;

namespace ExamenUH.Datos
{
    public static class PreguntaDatos
    {
        public static List<Pregunta> Listar()
        {
            return Consultar("dbo.usp_Pregunta_Consultar",
                dr => new Pregunta
                {
                    PreguntaID = (int)dr["PreguntaID"],
                    TipoID = (int)dr["TipoID"],
                    NombreTipo = (string)dr["NombreTipo"],
                    Enunciado = (string)dr["Enunciado"],
                    Activa = (bool)dr["Activa"],
                    CantidadRespuestas = (int)dr["CantidadRespuestas"]
                },
                P("@PreguntaID", null));
        }

        public static int Crear(Pregunta p)
        {
            return Escalar("dbo.usp_Pregunta_Crear", P("@TipoID", p.TipoID), P("@Enunciado", p.Enunciado));
        }

        public static int Modificar(Pregunta p)
        {
            return Escalar("dbo.usp_Pregunta_Modificar",
                P("@PreguntaID", p.PreguntaID), P("@TipoID", p.TipoID),
                P("@Enunciado", p.Enunciado), P("@Activa", p.Activa));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Pregunta_Borrar", P("@PreguntaID", id)); }
    }

    public static class RespuestaDatos
    {
        public static List<Respuesta> Listar(int preguntaId)
        {
            return Consultar("dbo.usp_Respuesta_Consultar",
                dr => new Respuesta
                {
                    RespuestaID = (int)dr["RespuestaID"],
                    PreguntaID = (int)dr["PreguntaID"],
                    Texto = (string)dr["Texto"],
                    EsCorrecta = (bool)dr["EsCorrecta"]
                },
                P("@PreguntaID", preguntaId));
        }

        public static int Crear(Respuesta r)
        {
            return Escalar("dbo.usp_Respuesta_Crear",
                P("@PreguntaID", r.PreguntaID), P("@Texto", r.Texto), P("@EsCorrecta", r.EsCorrecta));
        }

        public static int Modificar(Respuesta r)
        {
            return Escalar("dbo.usp_Respuesta_Modificar",
                P("@RespuestaID", r.RespuestaID), P("@Texto", r.Texto), P("@EsCorrecta", r.EsCorrecta));
        }

        public static int Borrar(int id) { return Escalar("dbo.usp_Respuesta_Borrar", P("@RespuestaID", id)); }
    }
}
