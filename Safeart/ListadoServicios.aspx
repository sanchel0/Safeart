<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoServicios.aspx.cs" Inherits="Safeart.ListadoServicios" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Mis Servicios</h2>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Filtros -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px;">
                <div style="flex: 1; min-width: 180px;">
                    <asp:Label ID="lblFiltroCategoria" runat="server" Text="Categoría" AssociatedControlID="ddlFiltroCategoria" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlFiltroCategoria" runat="server" CssClass="sa-input"></asp:DropDownList>
                </div>
                <div style="width: 130px;">
                    <asp:Label ID="lblPrecioMin" runat="server" Text="Precio mín." AssociatedControlID="txtPrecioMin" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPrecioMin" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div style="width: 130px;">
                    <asp:Label ID="lblPrecioMax" runat="server" Text="Precio máx." AssociatedControlID="txtPrecioMax" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPrecioMax" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <!-- Botón para Agregar Servicio -->
            <div style="margin-bottom: 20px; text-align: right;">
                <asp:Button ID="btnNuevo" runat="server" Text="+ Agregar Servicio" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnNuevo_Click" />
            </div>

            <!-- Grilla -->
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvServicios" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="ServicioId" OnRowCommand="gvServicios_RowCommand"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse;"
                    EmptyDataText="No se encontraron servicios que coincidan con los criterios ingresados.">
                    <Columns>
                        <asp:BoundField DataField="Titulo" HeaderText="Título" />
                        <asp:TemplateField HeaderText="Categoría">
                            <ItemTemplate>
                                <%# Server.HtmlEncode(Traducir((Eval("Categoria") ?? "").ToString())) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PrecioBase" HeaderText="Precio Base" DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="TiempoEstimadoDias" HeaderText="Días estimados" NullDisplayText="-" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <%# (bool)Eval("Activo") ? Traducir("Activo") : Traducir("Inactivo") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <div style="display: flex; gap: 6px;">
                                    <asp:Button ID="btnEditar" runat="server" Text="Modificar" CommandName="Modificar" CommandArgument='<%# Eval("ServicioId") %>' CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                    <asp:Button ID="btnAccionEstado" runat="server"
                                        Text='<%# (bool)Eval("Activo") ? Traducir("Eliminar") : Traducir("Activar") %>'
                                        CommandName='<%# (bool)Eval("Activo") ? "Eliminar" : "Activar" %>'
                                        CommandArgument='<%# Eval("ServicioId") %>'
                                        CssClass='<%# (bool)Eval("Activo") ? "sa-btn-danger" : "sa-btn-success" %>'
                                        style="padding: 6px 14px; font-size: 12px; width: auto;"
                                        OnClientClick='<%# (bool)Eval("Activo") ? ScriptConfirmarEliminar : "" %>' />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <sa:CtrlConfirmar ID="ctrlConfirmar" runat="server" />
        </div>
    </div>

</asp:Content>
