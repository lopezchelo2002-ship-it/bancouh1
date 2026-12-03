using System;
using System.Data;
using System.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Login_CL
    {
        public static DataTable ValidarUsuario(string correo, string clave)
        {
            DataTable dt = new DataTable();

            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave))
                return dt;

            using (SqlConnection conn = DBconn.obtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT UsuarioID, Nombre, CorreoElectronico
                  FROM dbo.Usuarios
                  WHERE CorreoElectronico = @Correo AND Clave = @Clave", conn))
            {
                cmd.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value = correo.Trim();
                cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 255).Value = clave;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }
    }
}