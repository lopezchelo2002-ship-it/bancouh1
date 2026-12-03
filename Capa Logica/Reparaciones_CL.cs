using System;
using System.Data;
using System.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Reparaciones_CL
    {
        public static DataTable ConsultarReparaciones(int? reparacionID = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_Reparaciones_Consultar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ReparacionID", (object)reparacionID ?? DBNull.Value));
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int AgregarReparacion(int equipoID, DateTime? fechaSolicitud, string estado)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Reparaciones_Crear", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@EquipoID", equipoID));
                    cmd.Parameters.Add(new SqlParameter("@FechaSolicitud", (object)fechaSolicitud ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@Estado", estado));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int ModificarReparacion(int reparacionID, int equipoID, DateTime fechaSolicitud, string estado)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Reparaciones_Modificar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ReparacionID", reparacionID));
                    cmd.Parameters.Add(new SqlParameter("@EquipoID", equipoID));
                    cmd.Parameters.Add(new SqlParameter("@FechaSolicitud", fechaSolicitud));
                    cmd.Parameters.Add(new SqlParameter("@Estado", estado));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int BorrarReparacion(int reparacionID)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Reparaciones_Borrar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ReparacionID", reparacionID));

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
