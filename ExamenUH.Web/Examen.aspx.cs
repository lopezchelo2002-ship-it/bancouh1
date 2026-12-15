using System;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web
{
    public partial class Examen : PaginaBase
    {
        // El intento vive en Session (servidor); la pregunta actual en ViewState (firmado).
        private int IntentoID
        {
            get { return Session["IntentoID"] is int ? (int)Session["IntentoID"] : 0; }
            set { if (value == 0) Session.Remove("IntentoID"); else Session["IntentoID"] = value; }
        }

        private int Orden
        {
            get { return ViewState["Orden"] is int ? (int)ViewState["Orden"] : 1; }
            set { ViewState["Orden"] = value; }
        }

        private int PreguntaID
        {
            get { return ViewState["PreguntaID"] is int ? (int)ViewState["PreguntaID"] : 0; }
            set { ViewState["PreguntaID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                lblMinimo.Text = ExamenLogica.NotaAprobatoria.ToString("0") + " puntos";
        }

        protected void btnComenzar_Click(object sender, EventArgs e)
        {
            try
            {
                IntentoID = ExamenLogica.Iniciar(Sesion.UsuarioID);
                MostrarPregunta(1);
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            Mover(-1);
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            Mover(+1);
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                GuardarSeleccion();
                int id = IntentoID;
                ExamenLogica.Finalizar(id, Sesion.UsuarioID);
                IntentoID = 0;
                Response.Redirect("~/Resultado.aspx?id=" + id, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
                ReiniciarVistaSiHaceFalta(ex);
            }
        }

        private void Mover(int delta)
        {
            try
            {
                GuardarSeleccion();
                MostrarPregunta(Orden + delta);
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
                ReiniciarVistaSiHaceFalta(ex);
            }
        }

        // Guarda la opcion marcada (si hay) antes de cambiar de pregunta.
        private void GuardarSeleccion()
        {
            if (IntentoID == 0)
                throw new ReglaNegocioException("No hay un examen en curso. Comience de nuevo.");
            if (rblOpciones.SelectedIndex >= 0)
            {
                ExamenLogica.GuardarRespuesta(IntentoID, Sesion.UsuarioID, PreguntaID,
                    AEntero(rblOpciones.SelectedValue));
            }
        }

        private void MostrarPregunta(int orden)
        {
            PreguntaExamen p = ExamenLogica.ObtenerPregunta(IntentoID, Sesion.UsuarioID, orden);
            ResumenIntento resumen = ExamenLogica.Resumen(IntentoID, Sesion.UsuarioID);

            Orden = p.Orden;
            PreguntaID = p.PreguntaID;

            lblNumero.Text = p.Orden.ToString();
            lblTotal.Text = p.TotalPreguntas.ToString();
            lblRespondidas.Text = resumen.Respondidas.ToString();
            lblEnunciado.Text = Server.HtmlEncode(p.Enunciado);

            int porcentaje = p.TotalPreguntas == 0 ? 0 : resumen.Respondidas * 100 / p.TotalPreguntas;
            barra.Style["width"] = porcentaje + "%";

            rblOpciones.Items.Clear();
            foreach (OpcionExamen o in p.Opciones)
            {
                ListItem item = new ListItem(o.Texto, o.RespuestaID.ToString());
                item.Selected = o.Seleccionada;
                rblOpciones.Items.Add(item);
            }

            btnAnterior.Enabled = p.Orden > 1;
            btnSiguiente.Enabled = p.Orden < p.TotalPreguntas;

            pnlInicio.Visible = false;
            pnlPregunta.Visible = true;
        }

        // Si el examen ya no existe (se finalizo en otra pestana), volver a la pantalla de inicio.
        private void ReiniciarVistaSiHaceFalta(Exception ex)
        {
            if (ex is ReglaNegocioException)
            {
                IntentoID = 0;
                pnlPregunta.Visible = false;
                pnlInicio.Visible = true;
            }
        }
    }
}
