using System;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web
{
    public partial class Resultado : PaginaBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int id = AEntero(Request.QueryString["id"]);
            if (id <= 0)
            {
                MostrarError(lblMensaje, new ReglaNegocioException("Resultado no encontrado."));
                return;
            }

            try
            {
                // La BD solo entrega el resultado si es del usuario (o si es administrador).
                ResultadoIntento r = ExamenLogica.ObtenerResultado(id, Sesion.UsuarioID, Sesion.EsAdmin);

                lblPersona.Text = Server.HtmlEncode(r.NombreCompleto);
                lblFecha.Text = r.FechaFin.HasValue ? r.FechaFin.Value.ToString("dd/MM/yyyy HH:mm") : "";
                lblNota.Text = r.Nota.ToString("0.##") + " / 100";
                divNota.Attributes["class"] = "nota-grande " + (r.Aprobado ? "nota-aprobada" : "nota-reprobada");
                lblEstado.Text = r.Aprobado ? "<span class='etiqueta etiqueta-ok'>APROBADO</span>"
                                            : "<span class='etiqueta etiqueta-mal'>REPROBADO</span>";
                lblAciertos.Text = r.Aciertos.ToString();
                lblTotal.Text = r.TotalPreguntas.ToString();

                gvDetalle.DataSource = r.Detalle;
                gvDetalle.DataBind();
                pnlResultado.Visible = true;
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void gvDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            DetallePregunta d = (DetallePregunta)e.Row.DataItem;
            e.Row.CssClass = d.Acerto ? "fila-acierto" : "fila-error";
        }
    }
}
