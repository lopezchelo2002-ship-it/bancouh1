using System;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web.Admin
{
    public partial class Usuarios : PaginaBase
    {
        protected override bool SoloAdmin { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            CargarListas();
            Cargar();
        }

        private void CargarListas()
        {
            try
            {
                ddlPersona.DataSource = PersonaLogica.Listar();
                ddlPersona.DataTextField = "NombreCompleto";
                ddlPersona.DataValueField = "PersonaID";
                ddlPersona.DataBind();
                ddlPersona.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                ddlRol.DataSource = RolesLogica.Listar();
                ddlRol.DataTextField = "Nombre";
                ddlRol.DataValueField = "RolID";
                ddlRol.DataBind();
                ddlRol.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        private void Cargar()
        {
            try
            {
                gvLista.DataSource = UsuarioLogica.Listar();
                gvLista.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        private void Limpiar()
        {
            hfID.Value = "0";
            ddlPersona.SelectedValue = "0";
            ddlRol.SelectedValue = "0";
            txtCorreo.Text = "";
            chkActivo.Checked = true;
            lblModo.Text = "Nuevo usuario";
            lblAyudaClave.Text = "Clave (8+ caracteres, letras y números)";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario u = new Usuario
                {
                    UsuarioID = AEntero(hfID.Value),
                    PersonaID = AEntero(ddlPersona.SelectedValue),
                    RolID = AEntero(ddlRol.SelectedValue),
                    Correo = txtCorreo.Text,
                    Activo = chkActivo.Checked
                };

                if (u.UsuarioID == 0)
                    UsuarioLogica.Crear(u, txtClave.Text);
                else
                    UsuarioLogica.Modificar(u, txtClave.Text);

                MostrarOk(lblMensaje, "Usuario guardado.");
                Limpiar();
                Cargar();
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            lblMensaje.Text = "";
        }

        protected void gvLista_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = AEntero(Convert.ToString(e.CommandArgument));
            try
            {
                if (e.CommandName == "Editar")
                {
                    Usuario u = UsuarioLogica.Listar().Find(x => x.UsuarioID == id);
                    if (u == null) return;
                    hfID.Value = u.UsuarioID.ToString();
                    ddlPersona.SelectedValue = u.PersonaID.ToString();
                    ddlRol.SelectedValue = u.RolID.ToString();
                    txtCorreo.Text = u.Correo;
                    chkActivo.Checked = u.Activo;
                    lblModo.Text = "Editando usuario " + u.UsuarioID;
                    lblAyudaClave.Text = "Clave nueva (deje vacío para no cambiarla)";
                }
                else if (e.CommandName == "Borrar")
                {
                    UsuarioLogica.Borrar(id, Sesion.UsuarioID);
                    MostrarOk(lblMensaje, "Usuario borrado.");
                    Limpiar();
                    Cargar();
                }
            }
            catch (Exception ex)
            {
                MostrarError(lblMensaje, ex);
            }
        }

        protected void gvLista_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            Usuario u = (Usuario)e.Row.DataItem;
            Label l = (Label)e.Row.FindControl("lblActivo");
            l.Text = u.Activo ? "Activo" : "Inactivo";
            l.CssClass = "etiqueta " + (u.Activo ? "etiqueta-ok" : "etiqueta-mal");
        }
    }
}
