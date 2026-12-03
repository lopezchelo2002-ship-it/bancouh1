using bancouh1.Capa_Logica;
using System;
using System.Web.UI.WebControls;

namespace bancouh1.Presentacion
{
    public partial class CatalogoEquipos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack)
            {
                CargarUsuarios();
                LlenarGrid();
            }
        }

        protected void CargarUsuarios()
        {
            ddlUsuario.DataSource = Usuarios_CL.ConsultarUsuarios();
            ddlUsuario.DataTextField = "Nombre";
            ddlUsuario.DataValueField = "UsuarioID";
            ddlUsuario.DataBind();
            ddlUsuario.Items.Insert(0, new ListItem("-- Seleccione un usuario --", ""));
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = Equipos_CL.ConsultarEquipos();
            GridView1.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int usuarioID;
            if (!int.TryParse(ddlUsuario.SelectedValue, out usuarioID))
            {
                lblMensaje.Text = "Seleccione un usuario valido.";
                return;
            }

            int nuevoID = Equipos_CL.AgregarEquipo(txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID);
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Equipo agregado correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el equipo.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id, usuarioID;
            if (!int.TryParse(txtEquipoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de equipo numerico.";
                return;
            }
            if (!int.TryParse(ddlUsuario.SelectedValue, out usuarioID))
            {
                lblMensaje.Text = "Seleccione un usuario valido.";
                return;
            }

            if (Equipos_CL.ModificarEquipo(id, txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID) > 0)
            {
                lblMensaje.Text = "Equipo modificado correctamente.";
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
            if (!int.TryParse(txtEquipoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID de equipo numerico.";
                return;
            }

            if (Equipos_CL.BorrarEquipo(id) > 0)
            {
                lblMensaje.Text = "Equipo borrado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista o no tenga reparaciones asociadas.";
            }
        }
    }
}
