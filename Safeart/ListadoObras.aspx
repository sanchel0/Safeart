<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoObras.aspx.cs" Inherits="Safeart.ListadoObras" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Mi Portafolio</h2>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Filtros -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px;">
                <div style="flex: 1; min-width: 200px;">
                    <asp:Label ID="lblBuscar" runat="server" Text="Buscar por título o descripción" AssociatedControlID="txtBuscar" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div style="width: 160px;">
                    <asp:Label ID="lblDesde" runat="server" Text="Desde" AssociatedControlID="txtDesde" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtDesde" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                </div>
                <div style="width: 160px;">
                    <asp:Label ID="lblHasta" runat="server" Text="Hasta" AssociatedControlID="txtHasta" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtHasta" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                </div>
                <div style="width: 170px;">
                    <asp:Label ID="lblEstado" runat="server" Text="Estado" AssociatedControlID="ddlEstado" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="sa-input">
                        <asp:ListItem Value="1" Text="Activas" />
                        <asp:ListItem Value="0" Text="Inactivas" />
                        <asp:ListItem Value="" Text="Todas" />
                    </asp:DropDownList>
                </div>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <!-- Botón para Cargar Archivo -->
            <div style="margin-bottom: 20px; text-align: right;">
                <asp:Button ID="btnNuevo" runat="server" Text="+ Cargar Archivo" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnNuevo_Click" />
            </div>

            <!-- Galería -->
            <asp:Panel ID="pnlVacio" runat="server" Visible="false">
                <p runat="server" style="text-align: center; color: var(--color-text-muted); padding: 30px 0;">No se encontraron archivos que coincidan con los filtros seleccionados.</p>
            </asp:Panel>

            <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 20px;">
                <asp:Repeater ID="rptObras" runat="server" OnItemCommand="rptObras_ItemCommand" OnItemDataBound="rptObras_ItemDataBound">
                    <ItemTemplate>
                        <div style="background-color: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); box-shadow: var(--shadow-card); overflow: hidden; display: flex; flex-direction: column;">

                            <img src='<%# ResolveUrl(Eval("UrlArchivo").ToString()) %>'
                                 alt='<%#: Eval("Titulo") %>'
                                 style='<%# (bool)Eval("Activo") ? "width:100%; height:160px; object-fit:cover;" : "width:100%; height:160px; object-fit:cover; opacity:0.45;" %>' />

                            <div style="padding: 14px; flex: 1;">
                                <div style="font-weight: 700; color: var(--color-primary); margin-bottom: 4px;">
                                    <%#: Eval("Titulo") %>
                                </div>
                                <div style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 8px;">
                                    <%#: Eval("Descripcion") %>
                                </div>
                                <div style="color: var(--color-text-muted); font-size: 12px;">
                                    <%# ((DateTime)Eval("FechaCreacion")).ToString("dd/MM/yyyy") %>
                                    · <strong><%#: EstadoTexto((bool)Eval("Activo"), (bool)Eval("BajaPorModeracion")) %></strong>
                                </div>
                            </div>

                            <div style="display: flex; gap: 6px; padding: 0 14px 14px 14px;">
                                <%-- Activa: Modificar + Eliminar --%>
                                <asp:Button ID="btnEditar" runat="server" Text="Modificar" CommandName="Modificar" CommandArgument='<%# Eval("ObraId") %>'
                                    CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px;"
                                    Visible='<%# (bool)Eval("Activo") %>' />
                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CommandName="Eliminar" CommandArgument='<%# Eval("ObraId") %>'
                                    CssClass="sa-btn-danger" style="padding: 6px 14px; font-size: 12px;"
                                    OnClientClick='<%# ScriptConfirmarEliminar %>'
                                    Visible='<%# (bool)Eval("Activo") %>' />
                                <%-- Inactiva por decisión del artista: Reactivar --%>
                                <asp:Button ID="btnReactivar" runat="server" Text="Reactivar" CommandName="Reactivar" CommandArgument='<%# Eval("ObraId") %>'
                                    CssClass="sa-btn-success" style="padding: 6px 14px; font-size: 12px;"
                                    Visible='<%# !(bool)Eval("Activo") && !(bool)Eval("BajaPorModeracion") %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <sa:CtrlConfirmar ID="ctrlConfirmar" runat="server" />
        </div>
    </div>

</asp:Content>
