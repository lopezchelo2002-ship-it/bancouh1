namespace ExamenUH.Entidades
{
    public class Pregunta
    {
        public int PreguntaID { get; set; }
        public int TipoID { get; set; }
        public string NombreTipo { get; set; }
        public string Enunciado { get; set; }
        public bool Activa { get; set; }
        public int CantidadRespuestas { get; set; }
    }

    public class Respuesta
    {
        public int RespuestaID { get; set; }
        public int PreguntaID { get; set; }
        public string Texto { get; set; }
        public bool EsCorrecta { get; set; }
    }
}
