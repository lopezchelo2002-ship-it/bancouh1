<%@ Page Title="Personas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Personas.aspx.cs" Inherits="ExamenUH.Web.Admin.Personas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Personas</h1>
    <p class="subtitulo">Datos personales. Cada usuario del sistema pertenece a una persona.</p>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <div class="tarjeta">
        <h2><asp:Label ID="lblModo" runat="server" Text="Nueva persona"></asp:Label></h2>
        <asp:HiddenField ID="hfID" runat="server" Value="0" />
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= txtNombre.ClientID %>">Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="100"></asp:TextBox>
            </div>
            <div class="campo-grupo">
                <label for="<%= txtApellido.ClientID %>">Apellido</label>
                <asp:TextBox ID="txtApellido" runat="server" MaxLength="100"></asp:TextBox>
            </div>
            <div class="campo-grupo">
                <label for="<%= txtTelefono.ClientID %>">Tel&eacute;fono (opcional)</label>
                <asp:TextBox ID="txtTelefono" runat="server" MaxLength="20"></asp:TextBox>
            </div>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-sec" OnClick="btnCancelar_Click" />
        </div>
    </div>

    <div class="tarjeta tabla-wrap">
        <asp:GridView ID="gvLista" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
            DataKeyNames="PersonaID" OnRowCommand="gvLista_RowCommand" EmptyDataText="No hay personas.">
            <Columns>
                <asp:BoundField DataField="PersonaID" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("PersonaID") %>' CssClass="enlace-accion"></asp:LinkButton>
                        <asp:LinkButton ID="lnkBorrar" runat="server" Text="Borrar" CommandName="Borrar" CommandArgument='<%# Eval("PersonaID") %>' CssClass="enlace-accion enlace-borrar"
                            OnClientClick="return confirm('¿Seguro que desea borrar esta persona?');"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
