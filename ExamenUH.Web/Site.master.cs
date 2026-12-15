using System;
using System.Web.UI.HtmlControls;
using ExamenUH.Entidades;

namespace ExamenUH.Web
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            SesionUsuario s = Session["Sesion"] as SesionUsuario;
            if (s == null)
                return;

            lblUsuario.Text = Server.HtmlEncode(s.NombreCompleto);
            lblRol.Text = Server.HtmlEncode(s.NombreRol);

            // El menu de administracion solo existe para el administrador.
            phAdmin.Visible = s.EsAdmin;

            MarcarActivo(new HtmlAnchor[] { mnuInicio, mnuExamen, mnuHistorial,
                mnuPreguntas, mnuUsuarios, mnuPersonas, mnuTipos, mnuRoles });
        }

        private void MarcarActivo(HtmlAnchor[] enlaces)
        {
            string actual = Request.Path;
            foreach (HtmlAnchor a in enlaces)
            {
                if (a == null) continue;
                string destino = ResolveUrl(a.HRef);
                if (string.Equals(actual, destino, StringComparison.OrdinalIgnoreCase))
                    a.Attributes["class"] = "activo";
            }
        }
    }
}
