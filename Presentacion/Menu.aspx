<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="bancouh1.Presentacion.Menu" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Menu Principal - BancoUH</title>
    <link rel="stylesheet" type="text/css" href="/css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ul>
                <li><a class="active" href="Menu.aspx">Inicio</a></li>
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoTecnicos.aspx">Tecnicos</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a href="CatalogoReparaciones.aspx">Reparaciones</a></li>
                <li><a href="CatalogoDetallesReparacion.aspx">Detalles</a></li>
                <li><a href="CatalogoAsignaciones.aspx">Asignaciones</a></li>
                <li><a href="Salir.aspx">Cerrar sesión</a></li>
            </ul>
            <h2>Sistema de Gestion de Reparaciones - BancoUH</h2>
            <p>Bienvenido, <asp:Label ID="lblUsuario" runat="server"></asp:Label>. Seleccione una opcion del menu superior para administrar los catalogos del sistema.</p>
        </div>
    </form>
</body>
</html>
