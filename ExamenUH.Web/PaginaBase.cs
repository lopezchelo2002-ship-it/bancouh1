using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;

namespace ExamenUH.Web
{
    // Toda pagina protegida hereda de aqui: si no hay sesion, manda al login.
    public class PaginaBase : Page
    {
        // Las paginas de administracion devuelven true.
        protected virtual bool SoloAdmin { get { return false; } }

        protected SesionUsuario Sesion
        {
            get { return Session["Sesion"] as SesionUsuario; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (Sesion == null)
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }
            if (SoloAdmin && !Sesion.EsAdmin)
            {
                Response.Redirect("~/Inicio.aspx", true);
                return;
            }
            // Amarra el ViewState a esta sesion (defensa contra CSRF).
            ViewStateUserKey = Session.SessionID;
            base.OnInit(e);
        }

        // Evita que el navegador guarde paginas con datos del usuario (boton "atras" tras cerrar sesion).
        protected override void OnPreRender(EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnPreRender(e);
        }

        protected void MostrarError(Label etiqueta, Exception ex)
        {
            etiqueta.CssClass = "alerta alerta-error";
            if (ex is ReglaNegocioException)
                etiqueta.Text = Server.HtmlEncode(ex.Message);
            else
                etiqueta.Text = "Ocurrio un error inesperado. Intente de nuevo.";
        }

        protected void MostrarOk(Label etiqueta, string mensaje)
        {
            etiqueta.CssClass = "alerta alerta-ok";
            etiqueta.Text = Server.HtmlEncode(mensaje);
        }

        protected static int AEntero(string texto)
        {
            int n;
            return int.TryParse(texto, out n) ? n : 0;
        }
    }
}
