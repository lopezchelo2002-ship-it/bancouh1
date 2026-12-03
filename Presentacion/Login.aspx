

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="bancouh1.Presentacion.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>BancoUH - Iniciar sesión</title>

    <link href="<%= ResolveUrl("~/css/Login.css") %>"
      rel="stylesheet"
      type="text/css" />
</head>

<body>

    <form id="form1" runat="server">

        <div class="login-container">

            <h2>BancoUH</h2>

            <p class="descripcion">
                Sistema de administración
                <br />
                Ingrese sus credenciales para continuar
            </p>

            <label for="txtCorreo">Correo electrónico</label>

            <asp:TextBox
                ID="txtCorreo"
                runat="server"
                TextMode="Email">
            </asp:TextBox>

            <br /><br />

            <label for="txtClave">Contraseña</label>

            <asp:TextBox
                ID="txtClave"
                runat="server"
                TextMode="Password">
            </asp:TextBox>

            <asp:Button
                ID="btnLogin"
                runat="server"
                Text="Iniciar sesión"
                OnClick="btnLogin_Click" />

            <asp:Label
                ID="lblMensaje"
                runat="server"
                CssClass="mensaje"
                ForeColor="Red">
            </asp:Label>

        </div>

    </form>

</body>
</html>

