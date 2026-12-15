using System;
using System.Web.UI.WebControls;
using ExamenUH.Entidades;
using ExamenUH.Logica;

namespace ExamenUH.Web.Admin
{
    public partial class Personas : PaginaBase
    {
        protected override bool SoloAdmin { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Cargar();
        }

        private void Cargar()
        {
            try
            {
                gvLista.DataSource = PersonaLogica.Listar();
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
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtTelefono.Text = "";
            lblModo.Text = "Nueva persona";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Persona p = new Persona
                {
                    PersonaID = AEntero(hfID.Value),
                    Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text,
                    Telefono = txtTelefono.Text
                };
                PersonaLogica.Guardar(p);
                MostrarOk(lblMensaje, "Persona guardada.");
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
                    Persona p = PersonaLogica.Listar().Find(x => x.PersonaID == id);
                    if (p == null) return;
                    hfID.Value = p.PersonaID.ToString();
                    txtNombre.Text = p.Nombre;
                    txtApellido.Text = p.Apellido;
                    txtTelefono.Text = p.Telefono;
                    lblModo.Text = "Editando persona " + p.PersonaID;
                }
                else if (e.CommandName == "Borrar")
                {
                    PersonaLogica.Borrar(id);
                    MostrarOk(lblMensaje, "Persona borrada.");
                    Limpiar();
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
