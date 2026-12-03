using System;
using System.Data;
using bancouh1.Capa_Logica;

namespace bancouh1.Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioID"] != null)
                Response.Redirect("Menu.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            try
            {
                DataTable dt = Login_CL.ValidarUsuario(txtCorreo.Text, txtClave.Text);
                if (dt.Rows.Count > 0)
                {
                    Session["UsuarioID"] = dt.Rows[0]["UsuarioID"].ToString();
                    Session["UsuarioNombre"] = dt.Rows[0]["Nombre"].ToString();
                    Session["UsuarioCorreo"] = dt.Rows[0]["CorreoElectronico"].ToString();
                    Response.Redirect("Menu.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    lblMensaje.Text = "Correo o contraseña incorrectos, o el usuario no está registrado.";
                }
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo validar el acceso. Verifique la conexión y que haya ejecutado la actualización SQL.";
            }
        }
    }
}