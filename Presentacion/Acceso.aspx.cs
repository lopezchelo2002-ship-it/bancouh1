using System;
namespace bancouh1.Presentacion
{
    public class Acceso
    {
        public static void Verificar(System.Web.UI.Page pagina)
        {
            if (pagina.Session["UsuarioID"] == null)
                pagina.Response.Redirect("~/Presentacion/Login.aspx", true);
        }
    }
}