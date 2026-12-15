using System;

namespace ExamenUH.Web
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(Session["Sesion"] == null ? "~/Login.aspx" : "~/Inicio.aspx");
        }
    }
}
