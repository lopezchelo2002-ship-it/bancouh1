using bancouh1.Capa_Logica;
using System;
using System.Web.UI.WebControls;

namespace bancouh1.Presentacion
{
    public partial class CatalogoAsignaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack)
            {
                CargarCombos();
                LlenarGrid();
            }
        }

        protected void CargarCombos()
        {
            ddlReparacion.DataSource = Reparaciones_CL.ConsultarReparaciones();
            ddlReparacion.DataTextField = "ReparacionID";
            ddlReparacion.DataValueField = "ReparacionID";
            ddlReparacion.DataBind();
            ddlReparacion.Items.Insert(0, new ListItem("-- Seleccione una reparacion --", ""));

            ddlTecnico.DataSource = Tecnicos_CL.ConsultarTecnicos();
            ddlTecnico.DataTextField = "Nombre";
            ddlTecnico.DataValueField = "TecnicoID";
            ddlTecnico.DataBind();
            ddlTecnico.Items.Insert(0, new ListItem("-- Seleccione un tecnico --", ""));
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = Asignaciones_CL.ConsultarAsignaciones();
            GridView1.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int repID, tecID;
            if (!int.TryParse(ddlReparacion.SelectedValue, out repID))
            {
                lblMensaje.Text = "Seleccione una reparacion valida.";
                return;
            }
            if (!int.TryParse(ddlTecnico.SelectedValue, out tecID))
            {
                lblMensaje.Text = "Seleccione un tecnico valido.";
                return;
            }

            DateTime? fechaAsig = null;
            if (!string.IsNullOrWhiteSpace(txtFechaAsignacion.Text))
            {
                DateTime dt;
                if (!DateTime.TryParse(txtFechaAsignacion.Text.Trim(), out dt))
                {
                    lblMensaje.Text = "Ingrese una fecha de asignacion valida.";
                    return;
                }
                fechaAsig = dt;
            }

            int nuevoID = Asignaciones_CL.AgregarAsignacion(repID, tecID, fechaAsig);
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Asignacion agregada correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar la asignacion.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id, repID, tecID;
            if (!int.TryParse(txtAsignacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de asignacion numerico.";
                return;
            }
            if (!int.TryParse(ddlReparacion.SelectedValue, out repID))
            {
                lblMensaje.Text = "Seleccione una reparacion valida.";
                return;
            }
            if (!int.TryParse(ddlTecnico.SelectedValue, out tecID))
            {
                lblMensaje.Text = "Seleccione un tecnico valido.";
                return;
            }

            DateTime fechaAsig = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(txtFechaAsignacion.Text) && !DateTime.TryParse(txtFechaAsignacion.Text.Trim(), out fechaAsig))
            {
                lblMensaje.Text = "Ingrese una fecha de asignacion valida.";
                return;
            }

            if (Asignaciones_CL.ModificarAsignacion(id, repID, tecID, fechaAsig) > 0)
            {
                lblMensaje.Text = "Asignacion modificada correctamente.";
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
            if (!int.TryParse(txtAsignacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de asignacion numerico.";
                return;
            }

            if (Asignaciones_CL.BorrarAsignacion(id) > 0)
            {
                lblMensaje.Text = "Asignacion borrada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista.";
            }
        }
    }
}
