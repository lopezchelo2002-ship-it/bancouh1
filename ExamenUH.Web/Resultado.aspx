<%@ Page Title="Resultado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Resultado.aspx.cs" Inherits="ExamenUH.Web.Resultado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Resultado del examen</h1>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <asp:Panel ID="pnlResultado" runat="server" Visible="false">
        <div class="tarjeta resultado-cabecera">
            <div class="subtitulo">Examen de <asp:Label ID="lblPersona" runat="server"></asp:Label> &middot; <asp:Label ID="lblFecha" runat="server"></asp:Label></div>
            <div class="nota-grande" id="divNota" runat="server"><asp:Label ID="lblNota" runat="server"></asp:Label></div>
            <div><asp:Label ID="lblEstado" runat="server"></asp:Label></div>
            <div class="resultado-detalle">Acertaste <strong><asp:Label ID="lblAciertos" runat="server"></asp:Label></strong> de <strong><asp:Label ID="lblTotal" runat="server"></asp:Label></strong> preguntas.</div>
        </div>

        <div class="tarjeta">
            <h2>Revisi&oacute;n pregunta por pregunta</h2>
            <div class="tabla-wrap">
                <asp:GridView ID="gvDetalle" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                    OnRowDataBound="gvDetalle_RowDataBound" EmptyDataText="Sin detalle.">
                    <Columns>
                        <asp:BoundField DataField="Orden" HeaderText="#" />
                        <asp:BoundField DataField="Enunciado" HeaderText="Pregunta" />
                        <asp:BoundField DataField="RespuestaElegida" HeaderText="Tu respuesta" NullDisplayText="(sin responder)" />
                        <asp:BoundField DataField="RespuestaCorrecta" HeaderText="Respuesta correcta" />
                        <asp:TemplateField HeaderText="Resultado">
                            <ItemTemplate>
                                <span class='<%# (bool)Eval("Acerto") ? "etiqueta etiqueta-ok" : "etiqueta etiqueta-mal" %>'><%# (bool)Eval("Acerto") ? "Acertada" : "Fallada" %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <div class="acciones">
        <a class="btn" href="Examen.aspx">Presentar otro examen</a>
        <a class="btn btn-sec" href="Historial.aspx">Ver historial</a>
    </div>
</asp:Content>
