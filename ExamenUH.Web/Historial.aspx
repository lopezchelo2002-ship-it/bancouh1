<%@ Page Title="Historial" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="ExamenUH.Web.Historial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Historial de ex&aacute;menes</h1>
    <p class="subtitulo"><asp:Label ID="lblAlcance" runat="server"></asp:Label></p>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <div class="tarjeta tabla-wrap">
        <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
            EmptyDataText="Todavía no hay exámenes registrados.">
            <Columns>
                <asp:BoundField DataField="IntentoID" HeaderText="#" />
                <asp:BoundField DataField="NombreCompleto" HeaderText="Estudiante" />
                <asp:BoundField DataField="FechaInicio" HeaderText="Inicio" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                <asp:BoundField DataField="Nota" HeaderText="Nota" DataFormatString="{0:0.##}" NullDisplayText="-" />
                <asp:TemplateField HeaderText="Aciertos">
                    <ItemTemplate><%# Eval("Aciertos") == null ? "-" : Eval("Aciertos") + " / " + Eval("TotalPreguntas") %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <span class='<%# (bool)Eval("Finalizado") ? "etiqueta etiqueta-ok" : "etiqueta etiqueta-aviso" %>'><%# (bool)Eval("Finalizado") ? "Finalizado" : "En curso" %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <a class="enlace-accion" href='Resultado.aspx?id=<%# Eval("IntentoID") %>' style='<%# (bool)Eval("Finalizado") ? "" : "display:none" %>'>Ver resultado</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
