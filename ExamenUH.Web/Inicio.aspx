<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ExamenUH.Web.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">

    <section class="portada">
        <h1>Hola, <asp:Label ID="lblNombre" runat="server"></asp:Label></h1>
        <p><asp:Label ID="lblSubtitulo" runat="server"></asp:Label></p>
    </section>

    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <section class="metricas">
        <div class="metrica">
            <div class="metrica-valor"><asp:Label ID="lblMetrica1" runat="server"></asp:Label></div>
            <div class="metrica-texto"><asp:Label ID="lblMetrica1Texto" runat="server"></asp:Label></div>
        </div>
        <div class="metrica">
            <div class="metrica-valor"><asp:Label ID="lblMetrica2" runat="server"></asp:Label></div>
            <div class="metrica-texto"><asp:Label ID="lblMetrica2Texto" runat="server"></asp:Label></div>
        </div>
        <div class="metrica">
            <div class="metrica-valor"><asp:Label ID="lblMetrica3" runat="server"></asp:Label></div>
            <div class="metrica-texto"><asp:Label ID="lblMetrica3Texto" runat="server"></asp:Label></div>
        </div>
    </section>

    <h2>Accesos r&aacute;pidos</h2>
    <section class="accesos">
        <a class="acceso" href="Examen.aspx"><strong>Presentar examen</strong><span><asp:Label ID="lblTextoExamen" runat="server"></asp:Label></span></a>
        <a class="acceso" href="Historial.aspx"><strong>Mi historial</strong><span>Revisa tus intentos y notas anteriores.</span></a>
        <asp:PlaceHolder ID="phAccesosAdmin" runat="server">
            <a class="acceso" href="Admin/Preguntas.aspx"><strong>Banco de preguntas</strong><span>Crea preguntas y sus opciones de respuesta.</span></a>
            <a class="acceso" href="Admin/Usuarios.aspx"><strong>Usuarios</strong><span>Administra cuentas, roles y estados.</span></a>
        </asp:PlaceHolder>
    </section>

</asp:Content>
