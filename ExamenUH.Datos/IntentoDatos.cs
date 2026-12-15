using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ExamenUH.Entidades;
using static ExamenUH.Datos.AccesoSql;

namespace ExamenUH.Datos
{
    public static class IntentoDatos
    {
        public static int Iniciar(int usuarioId, int? cantidad)
        {
            return Escalar("dbo.usp_Intento_Iniciar", P("@UsuarioID", usuarioId), P("@Cantidad", cantidad));
        }

        public static ResumenIntento Resumen(int intentoId, int usuarioId)
        {
            List<ResumenIntento> l = Consultar("dbo.usp_Intento_Resumen",
                dr => new ResumenIntento
                {
                    IntentoID = (int)dr["IntentoID"],
                    Estado = (string)dr["Estado"],
                    TotalPreguntas = (int)dr["TotalPreguntas"],
                    Respondidas = (int)dr["Respondidas"]
                },
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId));
            return l[0];
        }

        // Dos conjuntos de resultados: la pregunta y luego sus opciones.
        public static PreguntaExamen ObtenerPregunta(int intentoId, int usuarioId, int orden)
        {
            PreguntaExamen pregunta = new PreguntaExamen();
            ConsultarDos("dbo.usp_Intento_ObtenerPregunta",
                dr =>
                {
                    if (dr.Read())
                    {
                        pregunta.Orden = (int)dr["Orden"];
                        pregunta.TotalPreguntas = (int)dr["TotalPreguntas"];
                        pregunta.PreguntaID = (int)dr["PreguntaID"];
                        pregunta.Enunciado = (string)dr["Enunciado"];
                    }
                    if (dr.NextResult())
                    {
                        while (dr.Read())
                        {
                            pregunta.Opciones.Add(new OpcionExamen
                            {
                                RespuestaID = (int)dr["RespuestaID"],
                                Texto = (string)dr["Texto"],
                                Seleccionada = (bool)dr["Seleccionada"]
                            });
                        }
                    }
                },
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId), P("@Orden", orden));
            return pregunta;
        }

        public static void GuardarRespuesta(int intentoId, int usuarioId, int preguntaId, int respuestaId)
        {
            Ejecutar("dbo.usp_Intento_GuardarRespuesta",
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId),
                P("@PreguntaID", preguntaId), P("@RespuestaID", respuestaId));
        }

        public static List<DatoCalificacion> ObtenerParaCalificar(int intentoId, int usuarioId)
        {
            return Consultar("dbo.usp_Intento_ObtenerParaCalificar",
                dr => new DatoCalificacion
                {
                    PreguntaID = (int)dr["PreguntaID"],
                    RespuestaElegidaID = dr["RespuestaElegidaID"] == DBNull.Value ? (int?)null : (int)dr["RespuestaElegidaID"],
                    RespuestaCorrectaID = dr["RespuestaCorrectaID"] == DBNull.Value ? (int?)null : (int)dr["RespuestaCorrectaID"]
                },
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId));
        }

        public static void GuardarNota(int intentoId, int usuarioId, decimal nota, int aciertos)
        {
            Ejecutar("dbo.usp_Intento_GuardarNota",
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId),
                P("@Nota", nota), P("@Aciertos", aciertos));
        }

        public static ResultadoIntento ObtenerResultado(int intentoId, int usuarioId, bool esAdmin)
        {
            ResultadoIntento res = new ResultadoIntento();
            ConsultarDos("dbo.usp_Intento_ObtenerResultado",
                dr =>
                {
                    if (dr.Read())
                    {
                        res.IntentoID = (int)dr["IntentoID"];
                        res.FechaInicio = (DateTime)dr["FechaInicio"];
                        res.FechaFin = dr["FechaFin"] == DBNull.Value ? (DateTime?)null : (DateTime)dr["FechaFin"];
                        res.Nota = (decimal)dr["Nota"];
                        res.Aciertos = (int)dr["Aciertos"];
                        res.TotalPreguntas = (int)dr["TotalPreguntas"];
                        res.NombreCompleto = (string)dr["NombreCompleto"];
                    }
                    if (dr.NextResult())
                    {
                        while (dr.Read())
                        {
                            res.Detalle.Add(new DetallePregunta
                            {
                                Orden = (int)dr["Orden"],
                                Enunciado = (string)dr["Enunciado"],
                                RespuestaElegida = dr["RespuestaElegida"] == DBNull.Value ? null : (string)dr["RespuestaElegida"],
                                RespuestaCorrecta = dr["RespuestaCorrecta"] == DBNull.Value ? null : (string)dr["RespuestaCorrecta"],
                                Acerto = (bool)dr["Acerto"]
                            });
                        }
                    }
                },
                P("@IntentoID", intentoId), P("@UsuarioID", usuarioId), P("@EsAdmin", esAdmin));
            return res;
        }

        public static List<IntentoHistorial> Historial(int usuarioId, bool esAdmin)
        {
            return Consultar("dbo.usp_Intento_Historial",
                dr => new IntentoHistorial
                {
                    IntentoID = (int)dr["IntentoID"],
                    UsuarioID = (int)dr["UsuarioID"],
                    NombreCompleto = (string)dr["NombreCompleto"],
                    FechaInicio = (DateTime)dr["FechaInicio"],
                    FechaFin = dr["FechaFin"] == DBNull.Value ? (DateTime?)null : (DateTime)dr["FechaFin"],
                    Nota = dr["Nota"] == DBNull.Value ? (decimal?)null : (decimal)dr["Nota"],
                    Aciertos = dr["Aciertos"] == DBNull.Value ? (int?)null : (int)dr["Aciertos"],
                    Estado = (string)dr["Estado"],
                    TotalPreguntas = (int)dr["TotalPreguntas"]
                },
                P("@UsuarioID", usuarioId), P("@EsAdmin", esAdmin));
        }
    }
}
