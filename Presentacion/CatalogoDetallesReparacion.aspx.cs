using bancouh1.Capa_Logica;
using System;
using System.Web.UI.WebControls;

namespace bancouh1.Presentacion
{
    public partial class CatalogoDetallesReparacion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack)
            {
                CargarReparaciones();
                LlenarGrid();
            }
        }

        protected void CargarReparaciones()
        {
            ddlReparacion.DataSource = Reparaciones_CL.ConsultarReparaciones();
            ddlReparacion.DataTextField = "ReparacionID";
            ddlReparacion.DataValueField = "ReparacionID";
            ddlReparacion.DataBind();
            ddlReparacion.Items.Insert(0, new ListItem("-- Seleccione una reparacion --", ""));
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = DetallesReparacion_CL.ConsultarDetalles();
            GridView1.DataBind();
        }

        private bool ParseOptionalDate(string raw, out DateTime? result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(raw)) return true;
            DateTime dt;
            if (!DateTime.TryParse(raw.Trim(), out dt)) return false;
            result = dt;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int repID;
            if (!int.TryParse(ddlReparacion.SelectedValue, out repID))
            {
                lblMensaje.Text = "Seleccione una reparacion valida.";
                return;
            }

            DateTime? fIni, fFin;
            if (!ParseOptionalDate(txtFechaInicio.Text, out fIni) || !ParseOptionalDate(txtFechaFin.Text, out fFin))
            {
                lblMensaje.Text = "Verifique el formato de las fechas.";
                return;
            }

            int nuevoID = DetallesReparacion_CL.AgregarDetalle(repID, txtDescripcion.Text.Trim(), fIni, fFin);
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Detalle agregado correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el detalle.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id, repID;
            if (!int.TryParse(txtDetalleID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de detalle numerico.";
                return;
            }
            if (!int.TryParse(ddlReparacion.SelectedValue, out repID))
            {
                lblMensaje.Text = "Seleccione una reparacion valida.";
                return;
            }

            DateTime? fIni, fFin;
            if (!ParseOptionalDate(txtFechaInicio.Text, out fIni) || !ParseOptionalDate(txtFechaFin.Text, out fFin))
            {
                lblMensaje.Text = "Verifique el formato de las fechas.";
                return;
            }

            if (DetallesReparacion_CL.ModificarDetalle(id, repID, txtDescripcion.Text.Trim(), fIni, fFin) > 0)
            {
                lblMensaje.Text = "Detalle modificado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo modificar. Verifique que el ID exista.";
            }
        }

        protected void btnBorrar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDetalleID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de detalle numerico.";
                return;
            }

            if (DetallesReparacion_CL.BorrarDetalle(id) > 0)
            {
                lblMensaje.Text = "Detalle borrado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista.";
            }
        }
    }
}
