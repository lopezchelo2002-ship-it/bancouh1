using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace bancouh1.Presentacion
{
    public partial class Menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack) lblUsuario.Text = Convert.ToString(Session["UsuarioNombre"]);

        }
    }
}