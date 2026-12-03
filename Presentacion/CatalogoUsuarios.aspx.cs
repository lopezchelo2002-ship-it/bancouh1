using bancouh1.Capa_Logica;
using System;

namespace bancouh1.Presentacion
{
    public partial class CatalogoUsuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Acceso.Verificar(this);
            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = Usuarios_CL.ConsultarUsuarios();
            GridView1.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int nuevoID = Usuarios_CL.AgregarUsuario(txtNombre.Text.Trim(), txtCorreo.Text.Trim(), txtTelefono.Text.Trim());
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Usuario agregado correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el usuario. Verifique el correo y los datos.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID numerico.";
                return;
            }

            if (Usuarios_CL.ModificarUsuario(id, txtNombre.Text.Trim(), txtCorreo.Text.Trim(), txtTelefono.Text.Trim()) > 0)
            {
                lblMensaje.Text = "Usuario modificado correctamente.";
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
            if (!int.TryParse(txtUsuarioID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID numerico.";
                return;
            }

            if (Usuarios_CL.BorrarUsuario(id) > 0)
            {
                lblMensaje.Text = "Usuario borrado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista o no tenga equipos asociados.";
            }
        }
    }
}
