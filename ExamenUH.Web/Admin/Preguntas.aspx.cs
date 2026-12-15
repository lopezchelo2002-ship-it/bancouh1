using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web.Admin
{
    public partial class Preguntas : PaginaBase
    {
        protected override bool SoloAdmin { get { return true; } }

        // Maestro: pregunta que se esta editando y pregunta cuyas opciones se muestran.
        private int EditandoPregunta
        {
            get { return ViewState["EditPreg"] is int ? (int)ViewState["EditPreg"] : 0; }
            set { ViewState["EditPreg"] = value; }
        }

        private int PreguntaSel
        {
            get { return ViewState["PregSel"] is int ? (int)ViewState["PregSel"] : 0; }
            set { ViewState["PregSel"] = value; }
        }

        private int EditandoOpcion
        {
            get { return ViewState["EditOpc"] is int ? (int)ViewState["EditOpc"] : 0; }
            set { ViewState["EditOpc"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            try
            {
                ddlTipo.DataSource = TipoLogica.Listar();
                ddlTipo.DataTextField = "Nombre";
                ddlTipo.DataValueField = "TipoID";
                ddlTipo.DataBind();
                ddlTipo.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
            CargarPreguntas();
        }

        // ------------------------- MAESTRO: preguntas -------------------------

        private void CargarPreguntas()
        {
            try
            {
                gvPreguntas.DataSource = PreguntaLogica.Listar();
                gvPreguntas.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        private void LimpiarPregunta()
        {
            EditandoPregunta = 0;
            ddlTipo.SelectedValue = "0";
            txtEnunciado.Text = "";
            chkActiva.Checked = true;
            lblModo.Text = "Nueva pregunta";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Pregunta p = new Pregunta
                {
                    PreguntaID = EditandoPregunta,
                    TipoID = AEntero(ddlTipo.SelectedValue),
                    Enunciado = txtEnunciado.Text,
                    Activa = chkActiva.Checked
                };
                PreguntaLogica.Guardar(p);
                MostrarOk(lblMensaje, "Pregunta guardada.");
                LimpiarPregunta();
                CargarPreguntas();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarPregunta();
            lblMensaje.Text = "";
            lblMensaje.CssClass = "";
        }

        protected void gvPreguntas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = AEntero(Convert.ToString(e.CommandArgument));
            try
            {
                if (e.CommandName == "Editar")
                {
                    Pregunta p = PreguntaLogica.Listar().Find(x => x.PreguntaID == id);
                    if (p == null) return;
                    EditandoPregunta = p.PreguntaID;
                    ddlTipo.SelectedValue = p.TipoID.ToString();
                    txtEnunciado.Text = p.Enunciado;
                    chkActiva.Checked = p.Activa;
                    lblModo.Text = "Editando pregunta #" + p.PreguntaID;
                }
                else if (e.CommandName == "Opciones")
                {
                    AbrirOpciones(id);
                }
                else if (e.CommandName == "Eliminar")
                {
                    PreguntaLogica.Borrar(id);
                    if (PreguntaSel == id) CerrarOpciones();
                    MostrarOk(lblMensaje, "Pregunta eliminada.");
                    CargarPreguntas();
                }
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void gvPreguntas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            Pregunta p = (Pregunta)e.Row.DataItem;
            Label l = (Label)e.Row.FindControl("lblEstado");
            l.Text = p.Activa ? "Activa" : "Inactiva";
            l.CssClass = "etiqueta " + (p.Activa ? "etiqueta-ok" : "etiqueta-neutra");
        }

        // ------------------------- DETALLE: opciones -------------------------

        private void AbrirOpciones(int preguntaId)
        {
            Pregunta p = PreguntaLogica.Listar().Find(x => x.PreguntaID == preguntaId);
            if (p == null) return;

            PreguntaSel = preguntaId;
            lblPreguntaSel.Text = preguntaId.ToString();
            lblEnunciadoSel.Text = Server.HtmlEncode(p.Enunciado);
            LimpiarOpcion();
            CargarOpciones();
            pnlOpciones.Visible = true;
        }

        private void CerrarOpciones()
        {
            PreguntaSel = 0;
            pnlOpciones.Visible = false;
        }

        private void CargarOpciones()
        {
            List<Respuesta> lista = PreguntaLogica.ListarRespuestas(PreguntaSel);
            gvOpciones.DataSource = lista;
            gvOpciones.DataBind();

            string estado = PreguntaLogica.EstadoPregunta(lista);
            lblEstadoPregunta.CssClass = estado.StartsWith("Lista") ? "alerta alerta-ok" : "alerta alerta-info";
            lblEstadoPregunta.Text = Server.HtmlEncode(estado);
        }

        private void LimpiarOpcion()
        {
            EditandoOpcion = 0;
            txtTexto.Text = "";
            chkCorrecta.Checked = false;
            lblModoOpcion.Text = "Nueva opción";
        }

        protected void btnGuardarOpcion_Click(object sender, EventArgs e)
        {
            try
            {
                Respuesta r = new Respuesta
                {
                    RespuestaID = EditandoOpcion,
                    PreguntaID = PreguntaSel,
                    Texto = txtTexto.Text,
                    EsCorrecta = chkCorrecta.Checked
                };
                PreguntaLogica.GuardarRespuesta(r);
                MostrarOk(lblMensajeOpcion, "Opción guardada.");
                LimpiarOpcion();
                CargarOpciones();
                CargarPreguntas();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensajeOpcion, ex);
            }
        }

        protected void btnCancelarOpcion_Click(object sender, EventArgs e)
        {
            LimpiarOpcion();
            lblMensajeOpcion.Text = "";
            lblMensajeOpcion.CssClass = "";
        }

        protected void btnCerrarOpciones_Click(object sender, EventArgs e)
        {
            CerrarOpciones();
        }

        protected void gvOpciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = AEntero(Convert.ToString(e.CommandArgument));
            try
            {
                if (e.CommandName == "Editar")
                {
                    Respuesta r = PreguntaLogica.ListarRespuestas(PreguntaSel).Find(x => x.RespuestaID == id);
                    if (r == null) return;
                    EditandoOpcion = r.RespuestaID;
                    txtTexto.Text = r.Texto;
                    chkCorrecta.Checked = r.EsCorrecta;
                    lblModoOpcion.Text = "Editando opción #" + r.RespuestaID;
                }
                else if (e.CommandName == "Eliminar")
                {
                    PreguntaLogica.BorrarRespuesta(id);
                    MostrarOk(lblMensajeOpcion, "Opción eliminada.");
                    LimpiarOpcion();
                    CargarOpciones();
                    CargarPreguntas();
                }
            }
            catch (Exception ex)
            {
                MostrarError(lblMensajeOpcion, ex);
            }
        }

        protected void gvOpciones_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            Respuesta r = (Respuesta)e.Row.DataItem;
            Label l = (Label)e.Row.FindControl("lblCorrecta");
            l.Text = r.EsCorrecta ? "Correcta" : "";
            l.CssClass = r.EsCorrecta ? "etiqueta etiqueta-ok" : "";
        }
    }
}
