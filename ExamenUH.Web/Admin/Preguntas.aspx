<%@ Page Title="Preguntas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="ExamenUH.Web.Admin.Preguntas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphContenido" runat="server">
    <h1>Banco de preguntas</h1>
    <p class="subtitulo">Cada pregunta necesita al menos 2 opciones y exactamente 1 correcta para entrar al examen.</p>
    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <div class="tarjeta">
        <h2><asp:Label ID="lblModo" runat="server" Text="Nueva pregunta"></asp:Label></h2>
        <div class="formulario">
            <div class="campo-grupo">
                <label for="<%= ddlTipo.ClientID %>">Tipo</label>
                <asp:DropDownList ID="ddlTipo" runat="server"></asp:DropDownList>
            </div>
            <div class="campo-grupo">
                <label>&nbsp;</label>
                <label><asp:CheckBox ID="chkActiva" runat="server" Checked="true" Text="Pregunta activa" /></label>
            </div>
            <div class="campo-grupo ancho">
                <label for="<%= txtEnunciado.ClientID %>">Enunciado</label>
                <asp:TextBox ID="txtEnunciado" runat="server" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
            </div>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar pregunta" CssClass="btn" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-sec" OnClick="btnCancelar_Click" />
        </div>
    </div>

    <div class="tarjeta tabla-wrap">
        <asp:GridView ID="gvPreguntas" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
            DataKeyNames="PreguntaID" OnRowCommand="gvPreguntas_RowCommand" OnRowDataBound="gvPreguntas_RowDataBound"
            EmptyDataText="No hay preguntas.">
            <Columns>
                <asp:BoundField DataField="PreguntaID" HeaderText="ID" />
                <asp:BoundField DataField="NombreTipo" HeaderText="Tipo" />
                <asp:BoundField DataField="Enunciado" HeaderText="Enunciado" />
                <asp:BoundField DataField="CantidadRespuestas" HeaderText="Opciones" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate><asp:Label ID="lblEstado" runat="server"></asp:Label></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="Opciones" CommandArgument='<%# Eval("PreguntaID") %>' CssClass="enlace-accion" Text="Opciones" />
                        <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("PreguntaID") %>' CssClass="enlace-accion" Text="Editar" />
                        <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("PreguntaID") %>' CssClass="enlace-accion enlace-borrar" Text="Eliminar"
                            OnClientClick="return confirm('¿Eliminar la pregunta y todas sus opciones?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <%-- DETALLE: opciones de la pregunta seleccionada --%>
    <asp:Panel ID="pnlOpciones" runat="server" Visible="false" CssClass="tarjeta maestro-detalle">
        <h2>Opciones de la pregunta #<asp:Label ID="lblPreguntaSel" runat="server"></asp:Label></h2>
        <p><asp:Label ID="lblEnunciadoSel" runat="server"></asp:Label></p>
        <asp:Label ID="lblEstadoPregunta" runat="server"></asp:Label>
        <asp:Label ID="lblMensajeOpcion" runat="server"></asp:Label>

        <div class="formulario">
            <div class="campo-grupo ancho">
                <label for="<%= txtTexto.ClientID %>"><asp:Label ID="lblModoOpcion" runat="server" Text="Nueva opción"></asp:Label></label>
                <asp:TextBox ID="txtTexto" runat="server" MaxLength="300"></asp:TextBox>
            </div>
            <div class="campo-grupo">
                <label><asp:CheckBox ID="chkCorrecta" runat="server" Text="Es la respuesta correcta" /></label>
            </div>
        </div>
        <div class="acciones">
            <asp:Button ID="btnGuardarOpcion" runat="server" Text="Guardar opción" CssClass="btn" OnClick="btnGuardarOpcion_Click" />
            <asp:Button ID="btnCancelarOpcion" runat="server" Text="Cancelar" CssClass="btn btn-sec" OnClick="btnCancelarOpcion_Click" />
            <asp:Button ID="btnCerrarOpciones" runat="server" Text="Cerrar opciones" CssClass="btn btn-sec" OnClick="btnCerrarOpciones_Click" />
        </div>

        <div class="tabla-wrap" style="margin-top:1rem">
            <asp:GridView ID="gvOpciones" runat="server" AutoGenerateColumns="false" CssClass="tabla" GridLines="None"
                DataKeyNames="RespuestaID" OnRowCommand="gvOpciones_RowCommand" OnRowDataBound="gvOpciones_RowDataBound"
                EmptyDataText="Esta pregunta todavía no tiene opciones.">
                <Columns>
                    <asp:BoundField DataField="RespuestaID" HeaderText="ID" />
                    <asp:BoundField DataField="Texto" HeaderText="Opción" />
                    <asp:TemplateField HeaderText="Correcta">
                        <ItemTemplate><asp:Label ID="lblCorrecta" runat="server"></asp:Label></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("RespuestaID") %>' CssClass="enlace-accion" Text="Editar" />
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("RespuestaID") %>' CssClass="enlace-accion enlace-borrar" Text="Eliminar"
                                OnClientClick="return confirm('¿Eliminar esta opción?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
