using System;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web.Admin
{
    public partial class Roles : PaginaBase
    {
        protected override bool SoloAdmin { get { return true; } }

        private int EditandoID
        {
            get { return ViewState["EditandoID"] is int ? (int)ViewState["EditandoID"] : 0; }
            set { ViewState["EditandoID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Cargar();
        }

        private void Cargar()
        {
            try
            {
                gvLista.DataSource = RolesLogica.Listar();
                gvLista.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        private void LimpiarFormulario()
        {
            EditandoID = 0;
            txtNombre.Text = "";
            lblFormTitulo.Text = "Nuevo registro";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Rol x = new Rol { RolID = EditandoID, Nombre = txtNombre.Text };
                RolesLogica.Guardar(x);
                MostrarOk(lblMensaje, EditandoID == 0 ? "Registro creado." : "Registro actualizado.");
                LimpiarFormulario();
                Cargar();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
            lblMensaje.CssClass = "";
        }

        protected void gvLista_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = AEntero(Convert.ToString(e.CommandArgument));
            try
            {
                if (e.CommandName == "Editar")
                {
                    foreach (Rol x in RolesLogica.Listar())
                    {
                        if (x.RolID == id)
                        {
                            EditandoID = id;
                            txtNombre.Text = x.Nombre;
                            lblFormTitulo.Text = "Editando registro #" + id;
                        }
                    }
                }
                else if (e.CommandName == "Eliminar")
                {
                    RolesLogica.Borrar(id);
                    MostrarOk(lblMensaje, "Registro eliminado.");
                    LimpiarFormulario();
                    Cargar();
                }
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }
    }
}
