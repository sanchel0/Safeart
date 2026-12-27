<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ModeracionObras.aspx.cs" Inherits="Safeart.ModeracionObras" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .obras-contenedor { max-height: 65vh; overflow-y: auto; padding: 12px; border: 1px solid var(--color-border-dark); border-radius: var(--radius-sm); }
        .obras-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(260px, 1fr)); gap: 20px; align-items: start; }
        .obra-card { border: 1px solid var(--color-border-dark); border-radius: var(--radius-sm); background: white; padding: 12px; display: flex; flex-direction: column; gap: 8px; box-sizing: border-box; }
        .obra-img-wrap { display: flex; align-items: center; justify-content: center; height: 220px; background: #f3f3f3; border-radius: 4px; overflow: hidden; }
        .obra-img { max-width: 100%; max-height: 100%; object-fit: contain; }
        .obra-sin-vista { font-size: 12px; color: #666; }
        .obra-titulo { font-weight: bold; font-size: 15px; overflow-wrap: anywhere; }
        .obra-detalle { font-size: 12px; color: #666; overflow-wrap: anywhere; }
        .obra-desc { font-size: 12px; color: #444; max-height: 54px; overflow: hidden; overflow-wrap: anywhere; }
        .obra-acciones { display: flex; justify-content: flex-end; }
        .obra-header { display: flex; justify-content: space-between; align-items: flex-start; gap: 8px; }
        .obra-estado { font-size: 11px; padding: 3px 8px; border-radius: 10px; white-space: nowrap; }
        .estado-activa { background: #e3f4e6; color: #1e6b30; }
        .estado-baja { background: #f8e0dd; color: #a02c1f; }
        .obra-baja .obra-img { opacity: 0.45; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1100px;">

            <h2 runat="server" class="sa-title">Moderación de Obras</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Filtros -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px;">
                <div style="flex: 1; min-width: 180px;">
                    <asp:Label ID="lblFiltroTitulo" runat="server" Text="Título de la obra" AssociatedControlID="txtFiltroTitulo" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtFiltroTitulo" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div style="flex: 1; min-width: 180px;">
                    <asp:Label ID="lblFiltroArtista" runat="server" Text="Artista" AssociatedControlID="txtFiltroArtista" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtFiltroArtista" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div style="width: 170px;">
                    <asp:Label ID="lblFiltroEstado" runat="server" Text="Estado" AssociatedControlID="ddlFiltroEstado" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="sa-input"></asp:DropDownList>
                </div>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Buscar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <!-- Panel de baja (aparece al hacer clic en "Dar de baja") -->
            <asp:Panel ID="pnlBaja" runat="server" Visible="false" CssClass="sa-card"
                style="margin-bottom: 20px; border: 1px solid #c0392b; padding: 20px;">
                <h3 class="sa-title" style="font-size: 18px;">
                    <asp:Literal ID="litTituloBaja" runat="server"></asp:Literal>
                </h3>

                <asp:Label ID="lblMotivo" runat="server" Text="Motivo" AssociatedControlID="ddlMotivo" CssClass="sa-label"></asp:Label>
                <asp:DropDownList ID="ddlMotivo" runat="server" CssClass="sa-input"></asp:DropDownList>

                <asp:Label ID="lblObservacion" runat="server" Text="Observación (opcional)" AssociatedControlID="txtObservacion" CssClass="sa-label" style="margin-top: 10px; display: block;"></asp:Label>
                <asp:TextBox ID="txtObservacion" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" CssClass="sa-input"></asp:TextBox>

                <div style="display: flex; gap: 10px; margin-top: 15px;">
                    <asp:Button ID="btnConfirmarBaja" runat="server" Text="Confirmar baja" CssClass="sa-btn-danger" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarBaja_Click" />
                    <asp:Button ID="btnCancelarBaja" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnCancelarBaja_Click" />
                </div>
            </asp:Panel>

            <asp:Label ID="lblVacio" runat="server" Visible="false"></asp:Label>

            <!-- Tarjetas de obras -->
            <div id="contenedorObras" class="obras-contenedor">
                <div class="obras-grid">
                    <asp:Repeater ID="rptObras" runat="server" OnItemCommand="rptObras_ItemCommand">
                        <ItemTemplate>
                            <div class='<%# (bool)Eval("Activo") ? "obra-card" : "obra-card obra-baja" %>'>
                                <a href='<%#: ResolveUrl(Eval("UrlArchivo").ToString()) %>' target="_blank" class="obra-img-wrap">
                                    <asp:PlaceHolder runat="server" Visible='<%# EsImagen(Eval("UrlArchivo").ToString()) %>'>
                                        <img class="obra-img" loading="lazy"
                                            src='<%#: ResolveUrl(Eval("UrlArchivo").ToString()) %>'
                                            alt='<%#: Eval("Titulo") %>' />
                                    </asp:PlaceHolder>
                                    <asp:PlaceHolder runat="server" Visible='<%# !EsImagen(Eval("UrlArchivo").ToString()) %>'>
                                        <span class="obra-sin-vista"><%#: Eval("NombreArchivo") %></span>
                                    </asp:PlaceHolder>
                                </a>

                                <div class="obra-header">
                                    <div class="obra-titulo"><%#: Eval("Titulo") %></div>
                                    <span class='<%# (bool)Eval("Activo") ? "obra-estado estado-activa" : "obra-estado estado-baja" %>'>
                                        <%#: Traducir((bool)Eval("Activo") ? "Activa" : "Dada de baja") %>
                                    </span>
                                </div>
                                <div class="obra-detalle">
                                    <%#: Eval("NombreArtista") %> · <%#: ((DateTime)Eval("FechaCreacion")).ToString("dd/MM/yyyy") %>
                                </div>
                                <div class="obra-desc"><%#: Eval("Descripcion") %></div>

                                <div class="obra-acciones">
                                    <asp:Button ID="btnAccion" runat="server"
                                        Text='<%# Traducir((bool)Eval("Activo") ? "Dar de baja" : "Reactivar") %>'
                                        CommandName='<%# (bool)Eval("Activo") ? "Baja" : "Reactivar" %>'
                                        CommandArgument='<%# Eval("ObraId") %>'
                                        CssClass='<%# (bool)Eval("Activo") ? "sa-btn-danger" : "sa-btn-success" %>'
                                        style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

        </div>
    </div>

</asp:Content>