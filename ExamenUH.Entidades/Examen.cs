using System;
using System.Collections.Generic;

namespace ExamenUH.Entidades
{
    // Opcion que ve el estudiante. A proposito NO tiene EsCorrecta.
    public class OpcionExamen
    {
        public int RespuestaID { get; set; }
        public string Texto { get; set; }
        public bool Seleccionada { get; set; }
    }

    public class PreguntaExamen
    {
        public int Orden { get; set; }
        public int TotalPreguntas { get; set; }
        public int PreguntaID { get; set; }
        public string Enunciado { get; set; }
        public List<OpcionExamen> Opciones { get; set; }

        public PreguntaExamen()
        {
            Opciones = new List<OpcionExamen>();
        }
    }

    public class ResumenIntento
    {
        public int IntentoID { get; set; }
        public string Estado { get; set; }
        public int TotalPreguntas { get; set; }
        public int Respondidas { get; set; }
    }

    // Una fila por pregunta; la logica usa esto para calcular la nota.
    public class DatoCalificacion
    {
        public int PreguntaID { get; set; }
        public int? RespuestaElegidaID { get; set; }
        public int? RespuestaCorrectaID { get; set; }
    }

    public class DetallePregunta
    {
        public int Orden { get; set; }
        public string Enunciado { get; set; }
        public string RespuestaElegida { get; set; }
        public string RespuestaCorrecta { get; set; }
        public bool Acerto { get; set; }
    }

    public class ResultadoIntento
    {
        public int IntentoID { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal Nota { get; set; }
        public int Aciertos { get; set; }
        public int TotalPreguntas { get; set; }
        public string NombreCompleto { get; set; }
        public bool Aprobado { get; set; }
        public List<DetallePregunta> Detalle { get; set; }

        public ResultadoIntento()
        {
            Detalle = new List<DetallePregunta>();
        }
    }

    public class IntentoHistorial
    {
        public int IntentoID { get; set; }
        public int UsuarioID { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public decimal? Nota { get; set; }
        public int? Aciertos { get; set; }
        public string Estado { get; set; }
        public int TotalPreguntas { get; set; }
        public bool Finalizado { get { return Estado == "Finalizado"; } }
    }
}
