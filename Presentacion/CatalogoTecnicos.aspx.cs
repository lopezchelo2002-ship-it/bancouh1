using bancouh1.Capa_Logica;
using System;

namespace bancouh1.Presentacion
{
    public partial class CatalogoTecnicos : System.Web.UI.Page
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
            GridView1.DataSource = Tecnicos_CL.ConsultarTecnicos();
            GridView1.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int nuevoID = Tecnicos_CL.AgregarTecnico(txtNombre.Text.Trim(), txtEspecialidad.Text.Trim());
            if (nuevoID > 0)
            {
                lblMensaje.Text = "Tecnico agregado correctamente. ID: " + nuevoID;
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar el tecnico.";
            }
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID numerico.";
                return;
            }

            if (Tecnicos_CL.ModificarTecnico(id, txtNombre.Text.Trim(), txtEspecialidad.Text.Trim()) > 0)
            {
                lblMensaje.Text = "Tecnico modificado correctamente.";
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
            if (!int.TryParse(txtTecnicoID.Text.Trim(), out id))
            {
                lblMensaje.Text = "Ingrese un ID numerico.";
                return;
            }

            if (Tecnicos_CL.BorrarTecnico(id) > 0)
            {
                lblMensaje.Text = "Tecnico borrado correctamente.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo borrar. Verifique que el ID exista o no tenga asignaciones.";
            }
        }
    }
}
