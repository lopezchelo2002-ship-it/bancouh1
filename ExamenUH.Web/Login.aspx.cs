using System;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Sesion"] != null)
                Response.Redirect("~/Inicio.aspx", true);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            try
            {
                SesionUsuario s = AutenticacionLogica.IniciarSesion(txtCorreo.Text, txtClave.Text);
                if (s == null)
                {
                    // Mismo mensaje para correo inexistente, clave mala o usuario inactivo.
                    lblMensaje.Text = "Correo o contraseña incorrectos.";
                    return;
                }
                Session.Clear();
                Session["Sesion"] = s;
                Response.Redirect("~/Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception)
            {
                lblMensaje.Text = "No se pudo iniciar sesión. Intente más tarde.";
            }
        }
    }
}
