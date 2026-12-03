using System;
using System.Data;
using System.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Usuarios_CL
    {
        public static DataTable ConsultarUsuarios(int? usuarioID = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand("dbo.usp_Usuarios_Consultar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@UsuarioID", (object)usuarioID ?? DBNull.Value));
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int AgregarUsuario(string nombre, string correoElectronico, string telefono)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Usuarios_Crear", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@Nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@CorreoElectronico", correoElectronico));
                    cmd.Parameters.Add(new SqlParameter("@Telefono", string.IsNullOrWhiteSpace(telefono) ? (object)DBNull.Value : telefono));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int ModificarUsuario(int usuarioID, string nombre, string correoElectronico, string telefono)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Usuarios_Modificar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UsuarioID", usuarioID));
                    cmd.Parameters.Add(new SqlParameter("@Nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@CorreoElectronico", correoElectronico));
                    cmd.Parameters.Add(new SqlParameter("@Telefono", string.IsNullOrWhiteSpace(telefono) ? (object)DBNull.Value : telefono));

                    object res = cmd.ExecuteScalar();
                    return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
                }
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int BorrarUsuario(int usuarioID)
        {
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                using (SqlCommand cmd = new SqlCommand("dbo.usp_Usuarios_Borrar", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UsuarioID", usuarioID));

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
