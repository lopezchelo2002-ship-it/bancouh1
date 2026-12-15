using System;
using ExamenUH.Logica;

namespace ExamenUH.Web
{
    public partial class Historial : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            bool admin = Sesion.EsAdmin;
            lblAlcance.Text = admin ? "Como administrador ves los intentos de todos los usuarios."
                                    : "Estos son tus intentos de examen.";
            // Solo el administrador ve la columna del estudiante.
            gvHistorial.Columns[1].Visible = admin;

            try
            {
                gvHistorial.DataSource = ExamenLogica.Historial(Sesion.UsuarioID, admin);
                gvHistorial.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }
    }
}
