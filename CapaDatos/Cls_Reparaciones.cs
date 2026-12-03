using System;

namespace bancouh1.CapaDatos
{
    public class Cls_Reparaciones
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }

        public Cls_Reparaciones() { }

        public Cls_Reparaciones(int reparacionID, int equipoID, DateTime fechaSolicitud, string estado)
        {
            ReparacionID = reparacionID;
            EquipoID = equipoID;
            FechaSolicitud = fechaSolicitud;
            Estado = estado;
        }
    }
}
