<%@ Page Title="Tipos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tipos.aspx.cs" Inherits="ExamenUH.Web.Admin.Tipos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Tipos de pregunta</h1>
    <p class="subtitulo">Categorías en las que se agrupan las preguntas del banco.</p>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <div class="tarjeta">
        <h2><asp:Label ID="lblFormTitulo" runat="server" Text="Nuevo registro"></asp:Label></h2>
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= txtNombre.ClientID %>">Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="80"></asp:TextBox>
            </div>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-sec" OnClick="btnCancelar_Click" />
        </div>
    </div>

    <div class="tarjeta tabla-wrap">
        <asp:GridView ID="gvLista" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
            DataKeyNames="TipoID" OnRowCommand="gvLista_RowCommand" EmptyDataText="No hay registros.">
            <Columns>
                <asp:BoundField DataField="TipoID" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("TipoID") %>' CssClass="enlace-accion" Text="Editar" />
                        <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("TipoID") %>' CssClass="enlace-accion enlace-borrar" Text="Eliminar"
                            OnClientClick="return confirm('¿Eliminar este registro?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
