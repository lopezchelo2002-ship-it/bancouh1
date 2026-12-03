using System;
using System.Data;
using System.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class DetallesReparacion_CL
    {
        public static DataTable ConsultarDetalles(int? detalleID = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_DetallesReparacion_Consultar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DetalleID", (object)detalleID ?? DBNull.Value));
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int AgregarDetalle(int reparacionID, string descripcion, DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_DetallesReparacion_Crear", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ReparacionID", reparacionID));
                    cmd.Parameters.Add(new SqlParameter("@Descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", (object)fechaInicio ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@FechaFin", (object)fechaFin ?? DBNull.Value));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int ModificarDetalle(int detalleID, int reparacionID, string descripcion, DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_DetallesReparacion_Modificar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@DetalleID", detalleID));
                    cmd.Parameters.Add(new SqlParameter("@ReparacionID", reparacionID));
                    cmd.Parameters.Add(new SqlParameter("@Descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", (object)fechaInicio ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@FechaFin", (object)fechaFin ?? DBNull.Value));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int BorrarDetalle(int detalleID)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_DetallesReparacion_Borrar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@DetalleID", detalleID));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }
    }
}
