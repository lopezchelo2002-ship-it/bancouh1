using bancouh1.Capa_Logica;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace bancouh1.Presentacion
{
    public partial class CatalogoReparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack)
            {
                CargarEquipos();
                LlenarGrid();
            }
        }

        protected void CargarEquipos()
        {
            DataTable dt = Equipos_CL.ConsultarEquipos();
            dt.Columns.Add("DescripcionEquipo", typeof(string), "TipoEquipo + ' - ' + Modelo");
            ddlEquipo.DataSource = dt;
            ddlEquipo.DataTextField = "DescripcionEquipo";
            ddlEquipo.DataValueField = "EquipoID";
            ddlEquipo.DataBind();
            ddlEquipo.Items.Insert(0, new ListItem("-- Seleccione un equipo --", ""));
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = Reparaciones_CL.ConsultarReparaciones();
            GridView1.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int equipoID;
            if (!int.TryParse(ddlEquipo.SelectedValue, out equipoID))
            {
                lblMensaje.Text = "Seleccione un equipo valido.";
                return;
            }

            DateTime? fechaSol = null;
            if (!string.IsNullOrWhiteSpace(txtFechaSolicitud.Text))
            {
                DateTime parsed;
                if (!DateTime.TryParse(txtFechaSolicitud.Text.Trim(), out parsed))
                {
                    lblMensaje.Text = "Ingrese una fecha de solicitud valida.";
                    return;
                }
                fechaSol = parsed;
            }

            int nuevoID = Reparaciones_CL.AgregarReparacion(equipoID, fechaSol, txtEstado.Text.Trim());
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Reparacion agregada correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar la reparacion.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id, equipoID;
            if (!int.TryParse(txtReparacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de reparacion numerico.";
                return;
            }
            if (!int.TryParse(ddlEquipo.SelectedValue, out equipoID))
            {
                lblMensaje.Text = "Seleccione un equipo valido.";
                return;
            }

            DateTime fechaSol = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(txtFechaSolicitud.Text) && !DateTime.TryParse(txtFechaSolicitud.Text.Trim(), out fechaSol))
            {
                lblMensaje.Text = "Ingrese una fecha de solicitud valida.";
                return;
            }

            if (Reparaciones_CL.ModificarReparacion(id, equipoID, fechaSol, txtEstado.Text.Trim()) > 0)
            {
                lblMensaje.Text = "Reparacion modificada correctamente.";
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
            if (!int.TryParse(txtReparacionID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de reparacion numerico.";
                return;
            }

            if (Reparaciones_CL.BorrarReparacion(id) > 0)
            {
                lblMensaje.Text = "Reparacion borrada correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista o no tenga detalles/asignaciones.";
            }
        }
    }
}
