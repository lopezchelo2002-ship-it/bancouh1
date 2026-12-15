using System;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web
{
    public partial class Inicio : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            SesionUsuario s = Sesion;
            lblNombre.Text = Server.HtmlEncode(s.NombreCompleto);
            phAccesosAdmin.Visible = s.EsAdmin;

            try
            {
                ResumenInicio r = InicioLogica.Obtener(s);

                if (s.EsAdmin)
                {
                    lblSubtitulo.Text = "Panel de administración de la plataforma de exámenes.";
                    lblMetrica1.Text = r.Preguntas.ToString();
                    lblMetrica1Texto.Text = "preguntas en el banco";
                    lblMetrica2.Text = r.Usuarios.ToString();
                    lblMetrica2Texto.Text = "usuarios registrados";
                    lblMetrica3.Text = r.Intentos.ToString();
                    lblMetrica3Texto.Text = "intentos de examen";
                }
                else
                {
                    lblSubtitulo.Text = "Bienvenido a tu espacio de exámenes.";
                    lblMetrica1.Text = r.Intentos.ToString();
                    lblMetrica1Texto.Text = "exámenes presentados";
                    lblMetrica2.Text = r.MejorNota.HasValue ? r.MejorNota.Value.ToString("0.##") : "-";
                    lblMetrica2Texto.Text = "mejor nota";
                    lblMetrica3.Text = r.UltimaNota.HasValue ? r.UltimaNota.Value.ToString("0.##") : "-";
                    lblMetrica3Texto.Text = "última nota";
                }
                lblTextoExamen.Text = r.TieneExamenEnCurso
                    ? "Tienes un examen en curso. ¡Continúalo!"
                    : "Comienza un nuevo examen.";
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
                lblTextoExamen.Text = "Comienza un nuevo examen.";
            }
        }
    }
}
