using System;

namespace bancouh1.CapaDatos
{
    public class Cls_DetallesReparacion
    {
        public int DetalleID { get; set; }
        public int ReparacionID { get; set; }
        public string Descripcion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public Cls_DetallesReparacion() { }

        public Cls_DetallesReparacion(int detalleID, int reparacionID, string descripcion, DateTime? fechaInicio, DateTime? fechaFin)
        {
            DetalleID = detalleID;
            ReparacionID = reparacionID;
            Descripcion = descripcion;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
        }
    }
}
