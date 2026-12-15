<%@ Page Title="Examen" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Examen.aspx.cs" Inherits="ExamenUH.Web.Examen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Examen</h1>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <asp:Panel ID="pnlInicio" runat="server" CssClass="tarjeta">
        <h2>Antes de comenzar</h2>
        <p>Cada pregunta tiene una sola respuesta correcta. Puedes ir y volver entre preguntas y cambiar tus respuestas hasta que presiones <strong>Finalizar</strong>. Las preguntas sin responder cuentan como incorrectas. Se aprueba con <asp:Label ID="lblMinimo" runat="server"></asp:Label> o m&aacute;s.</p>
        <p>Si dejas un examen a medias, aqu&iacute; podr&aacute;s retomarlo donde lo dejaste.</p>
        <div class="acciones">
            <asp:Button ID="btnComenzar" runat="server" Text="Comenzar / continuar examen" CssClass="btn" OnClick="btnComenzar_Click" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlPregunta" runat="server" Visible="false">
        <div class="examen-cabecera">
            <span>Pregunta <asp:Label ID="lblNumero" runat="server"></asp:Label> de <asp:Label ID="lblTotal" runat="server"></asp:Label></span>
            <span><asp:Label ID="lblRespondidas" runat="server"></asp:Label> respondidas</span>
        </div>
        <div class="progreso"><div class="progreso-barra" id="barra" runat="server"></div></div>

        <div class="tarjeta">
            <div class="pregunta-texto"><asp:Label ID="lblEnunciado" runat="server"></asp:Label></div>
            <asp:RadioButtonList ID="rblOpciones" runat="server" CssClass="opciones" RepeatLayout="Table"></asp:RadioButtonList>
        </div>

        <div class="nav-examen">
            <asp:Button ID="btnAnterior" runat="server" Text="&laquo; Anterior" CssClass="btn btn-sec" OnClick="btnAnterior_Click" />
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente &raquo;" CssClass="btn" OnClick="btnSiguiente_Click" />
            <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar examen" CssClass="btn btn-ok" OnClick="btnFinalizar_Click"
                OnClientClick="return confirm('¿Finalizar el examen? Las preguntas sin responder cuentan como incorrectas y ya no podrás cambiar nada.');" />
        </div>
    </asp:Panel>

</asp:Content>
