<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="BuscarServicios.aspx.cs" Inherits="Safeart.BuscarServicios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Buscar Servicios</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Buscador y filtros -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 25px;">
                <div style="flex: 1; min-width: 200px;">
                    <asp:Label ID="lblBuscar" runat="server" Text="Palabras clave" AssociatedControlID="txtBuscar" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                </div>
                <div style="width: 180px;">
                    <asp:Label ID="lblCategoria" runat="server" Text="Categoría" AssociatedControlID="ddlCategoria" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="sa-input"></asp:DropDownList>
                </div>
                <div style="width: 120px;">
                    <asp:Label ID="lblPrecioMin" runat="server" Text="Precio mín." AssociatedControlID="txtPrecioMin" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPrecioMin" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div style="width: 120px;">
                    <asp:Label ID="lblPrecioMax" runat="server" Text="Precio máx." AssociatedControlID="txtPrecioMax" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPrecioMax" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <div>
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnBuscar_Click" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <!-- Detalle ampliado (se muestra en la misma interfaz) -->
            <asp:Panel ID="pnlDetalle" runat="server" Visible="false"
                style="border: 2px solid var(--color-accent); border-radius: var(--radius-md); background-color: var(--color-accent-light); padding: 20px; margin-bottom: 25px;">

                <div style="display: flex; justify-content: space-between; gap: 15px; flex-wrap: wrap;">
                    <div style="flex: 1; min-width: 240px;">
                        <div style="font-size: 18px; font-weight: 700; color: var(--color-primary);">
                            <asp:Literal ID="litDetTitulo" runat="server" Mode="Encode" />
                        </div>
                        <div style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 12px;">
                            <asp:Literal ID="litDetCategoria" runat="server" Mode="Encode" />
                        </div>
                        <div style="white-space: pre-line; margin-bottom: 12px;"><asp:Literal ID="litDetDescripcion" runat="server" Mode="Encode" /></div>
                    </div>
                    <div style="min-width: 220px;">
                        <div runat="server" class="sa-label">Precio base</div>
                        <div style="margin-bottom: 10px; font-weight: 700; color: var(--color-accent);">
                            <asp:Literal ID="litDetPrecio" runat="server" Mode="Encode" />
                        </div>
                        <div runat="server" class="sa-label">Tiempo estimado</div>
                        <div style="margin-bottom: 10px;">
                            <asp:Literal ID="litDetDias" runat="server" Mode="Encode" />
                        </div>
                        <div runat="server" class="sa-label">Artista</div>
                        <div style="margin-bottom: 10px;">
                            <asp:HyperLink ID="lnkArtista" runat="server" style="color: var(--color-accent); font-weight: 600;"></asp:HyperLink>
                        </div>
                    </div>
                </div>

                <div style="display: flex; gap: 10px; margin-top: 10px;">
                    <asp:Button ID="btnContratarDetalle" runat="server" Text="Solicitar Contratación" CssClass="sa-btn-primary" style="width: auto; padding: 8px 18px;" OnClick="btnContratarDetalle_Click" />
                    <asp:Button ID="btnCerrarDetalle" runat="server" Text="Cerrar" CssClass="sa-btn-secondary" style="width: auto; padding: 8px 18px;" OnClick="btnCerrarDetalle_Click" />
                </div>
            </asp:Panel>

            <!-- Sin resultados -->
            <asp:Panel ID="pnlVacio" runat="server" Visible="false">
                <p runat="server" style="text-align: center; color: var(--color-text-muted); padding: 30px 0;">No existen servicios que coincidan con los criterios de búsqueda ingresados.</p>
            </asp:Panel>

            <!-- Resultados -->
            <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 20px;">
                <asp:Repeater ID="rptServicios" runat="server" OnItemCommand="rptServicios_ItemCommand">
                    <ItemTemplate>
                        <div style="background-color: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); box-shadow: var(--shadow-card); padding: 16px; display: flex; flex-direction: column;">

                            <div style="font-weight: 700; color: var(--color-primary); margin-bottom: 2px;">
                                <%# Server.HtmlEncode(Eval("Titulo").ToString()) %>
                            </div>
                            <div style="color: var(--color-text-muted); font-size: 12px; margin-bottom: 8px;">
                                <%# Server.HtmlEncode(Traducir(Eval("Categoria").ToString())) %> &middot; <%# Server.HtmlEncode(Traducir("por")) %> <%# Server.HtmlEncode((Eval("NombreArtista") ?? "").ToString()) %>
                            </div>
                            <div style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 10px; flex: 1;">
                                <%# Server.HtmlEncode(Resumir(Eval("Descripcion"))) %>
                            </div>
                            <div style="display: flex; justify-content: space-between; margin-bottom: 12px;">
                                <span style="font-weight: 700; color: var(--color-accent);"><%# Eval("PrecioBase", "{0:C2}") %></span>
                                <span style="color: var(--color-text-muted); font-size: 12px;"><%# Dias(Eval("TiempoEstimadoDias")) %></span>
                            </div>

                            <div style="display: flex; gap: 6px;">
                                <asp:Button ID="btnDetalle" runat="server" Text="Ver Detalles" CommandName="Detalle" CommandArgument='<%# Eval("ServicioId") %>' CssClass="sa-btn-secondary" style="padding: 6px 12px; font-size: 12px;" CausesValidation="false" />
                                <asp:Button ID="btnContratar" runat="server" Text="Contratar" CommandName="Contratar" CommandArgument='<%# Eval("ServicioId") %>' CssClass="sa-btn-primary" style="padding: 6px 12px; font-size: 12px;" CausesValidation="false" Visible='<%# PuedeContratar() %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </div>
    </div>

</asp:Content>