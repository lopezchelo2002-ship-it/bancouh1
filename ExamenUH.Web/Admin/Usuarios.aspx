<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ExamenUH.Web.Admin.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Usuarios</h1>
    <p class="subtitulo">Cuentas de acceso. Las claves se guardan cifradas (hash) y nunca se muestran.</p>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <div class="tarjeta">
        <h2><asp:Label ID="lblModo" runat="server" Text="Nuevo usuario"></asp:Label></h2>
        <asp:HiddenField ID="hfID" runat="server" Value="0" />
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= ddlPersona.ClientID %>">Persona</label>
                <asp:DropDownList ID="ddlPersona" runat="server"></asp:DropDownList>
            </div>
            <div class="campo-grupo">
                <label for="<%= ddlRol.ClientID %>">Rol</label>
                <asp:DropDownList ID="ddlRol" runat="server"></asp:DropDownList>
            </div>
            <div class="campo-grupo">
                <label for="<%= txtCorreo.ClientID %>">Correo</label>
                <asp:TextBox ID="txtCorreo" runat="server" MaxLength="100"></asp:TextBox>
            </div>
            <div class="campo-grupo">
                <label for="<%= txtClave.ClientID %>"><asp:Label ID="lblAyudaClave" runat="server" Text="Clave (8+ caracteres, letras y números)"></asp:Label></label>
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password"></asp:TextBox>
            </div>
            <div class="campo-grupo">
                <label>&nbsp;</label>
                <label><asp:CheckBox ID="chkActivo" runat="server" Checked="true" Text="Usuario activo" /></label>
            </div>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-sec" OnClick="btnCancelar_Click" />
        </div>
    </div>

    <div class="tarjeta tabla-wrap">
        <asp:GridView ID="gvLista" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
            DataKeyNames="UsuarioID" OnRowCommand="gvLista_RowCommand" OnRowDataBound="gvLista_RowDataBound" EmptyDataText="No hay usuarios.">
            <Columns>
                <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                <asp:BoundField DataField="NombreCompleto" HeaderText="Persona" />
                <asp:BoundField DataField="Correo" HeaderText="Correo" />
                <asp:BoundField DataField="NombreRol" HeaderText="Rol" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate><asp:Label ID="lblActivo" runat="server"></asp:Label></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEditar" runat="server" Text="Editar" CommandName="Editar" CommandArgument='<%# Eval("UsuarioID") %>' CssClass="enlace-accion"></asp:LinkButton>
                        <asp:LinkButton ID="lnkBorrar" runat="server" Text="Borrar" CommandName="Borrar" CommandArgument='<%# Eval("UsuarioID") %>' CssClass="enlace-accion enlace-borrar"
                            OnClientClick="return confirm('¿Seguro que desea borrar este usuario?');"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
