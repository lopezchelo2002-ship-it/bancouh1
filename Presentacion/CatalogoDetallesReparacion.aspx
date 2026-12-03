<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoDetallesReparacion.aspx.cs" Inherits="bancouh1.Presentacion.CatalogoDetallesReparacion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Catalogo de Detalles de Reparacion</title>
    <link rel="stylesheet" type="text/css" href="/css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ul>
                <li><a href="Menu.aspx">Inicio</a></li>
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoTecnicos.aspx">Tecnicos</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a href="CatalogoReparaciones.aspx">Reparaciones</a></li>
                <li><a class="active" href="CatalogoDetallesReparacion.aspx">Detalles</a></li>
                <li><a href="CatalogoAsignaciones.aspx">Asignaciones</a></li>
            </ul>
            <h2>Catalogo de Detalles de Reparacion</h2>
            <p>Agregar, modificar y borrar detalles de reparacion.</p>

            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
            <br />

            <div>
                <label for="txtDetalleID">ID del detalle (para modificar o borrar):</label>
                <asp:TextBox ID="txtDetalleID" runat="server"></asp:TextBox>
                <br />

                <label for="ddlReparacion">Reparacion:</label>
                <asp:DropDownList ID="ddlReparacion" runat="server"></asp:DropDownList>
                <br />

                <label for="txtDescripcion">Descripcion:</label>
                <asp:TextBox ID="txtDescripcion" runat="server"></asp:TextBox>
                <br />

                <label for="txtFechaInicio">Fecha inicio (opcional, yyyy-MM-dd):</label>
                <asp:TextBox ID="txtFechaInicio" runat="server"></asp:TextBox>
                <br />

                <label for="txtFechaFin">Fecha fin (opcional, yyyy-MM-dd):</label>
                <asp:TextBox ID="txtFechaFin" runat="server"></asp:TextBox>
                <br />
            </div>
            <br />

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnModificar" runat="server" Text="Modificar" OnClick="btnModificar_Click" />
            <asp:Button ID="btnBorrar" runat="server" Text="Borrar" OnClick="btnBorrar_Click" />
            <br /><br />
            <asp:Label ID="lblMensaje" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>
