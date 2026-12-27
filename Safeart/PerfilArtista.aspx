<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="PerfilArtista.aspx.cs" Inherits="Safeart.PerfilArtista" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <div runat="server" style="margin-bottom: 15px;">
                <a href="BuscarArtistas.aspx"
                   runat="server" style="display: inline-block; padding: 8px 16px; background-color: var(--color-primary); color: #FFFFFF; text-decoration: none; border-radius: var(--radius-sm); font-weight: 700; font-size: 13px;">Volver a la búsqueda</a>
            </div>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <asp:Panel ID="pnlContenido" runat="server" Visible="false">

                <!-- Cabecera: solo nombre de usuario -->
                <h2 class="sa-title" style="margin-bottom: 30px;">@<asp:Literal ID="litUsername" runat="server" Mode="Encode" /></h2>

                <!-- Portafolio -->
                <h3 runat="server" style="color: var(--color-primary); border-bottom: 2px solid var(--color-accent); padding-bottom: 6px;">Portafolio</h3>

                <asp:Panel ID="pnlSinObras" runat="server" Visible="false">
                    <p runat="server" style="color: var(--color-text-muted);">El artista todavía no publicó obras.</p>
                </asp:Panel>

                <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 16px; margin-bottom: 35px;">
                    <asp:Repeater ID="rptObras" runat="server">
                        <ItemTemplate>
                            <div style="background-color: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); overflow: hidden;">
                                <img src='<%# ResolveUrl(Eval("UrlArchivo").ToString()) %>'
                                     alt='<%# Server.HtmlEncode(Eval("Titulo").ToString()) %>'
                                     style="width: 100%; height: 150px; object-fit: cover; background-color: var(--color-bg-app);" />
                                <div style="padding: 10px;">
                                    <div style="font-weight: 600; color: var(--color-primary); font-size: 13px;">
                                        <%# Server.HtmlEncode(Eval("Titulo").ToString()) %>
                                    </div>
                                    <div style="color: var(--color-text-muted); font-size: 12px;">
                                        <%# Server.HtmlEncode(Resumir(Eval("Descripcion"), 60)) %>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- Servicios -->
                <h3 runat="server" style="color: var(--color-primary); border-bottom: 2px solid var(--color-accent); padding-bottom: 6px;">Servicios disponibles</h3>

                <asp:Panel ID="pnlSinServicios" runat="server" Visible="false">
                    <p runat="server" style="color: var(--color-text-muted);">El artista no tiene servicios disponibles por el momento.</p>
                </asp:Panel>

                <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 20px;">
                    <asp:Repeater ID="rptServicios" runat="server" OnItemCommand="rptServicios_ItemCommand">
                        <ItemTemplate>
                            <div style="background-color: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); box-shadow: var(--shadow-card); padding: 16px; display: flex; flex-direction: column;">
                                <div style="font-weight: 700; color: var(--color-primary); margin-bottom: 2px;">
                                    <%# Server.HtmlEncode(Eval("Titulo").ToString()) %>
                                </div>
                                <div style="color: var(--color-text-muted); font-size: 12px; margin-bottom: 8px;">
                                    <%# Server.HtmlEncode(Traducir(Eval("Categoria").ToString())) %>
                                </div>
                                <div style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 10px; flex: 1;">
                                    <%# Server.HtmlEncode(Resumir(Eval("Descripcion"), 100)) %>
                                </div>
                                <div style="display: flex; justify-content: space-between; margin-bottom: 12px;">
                                    <span style="font-weight: 700; color: var(--color-accent);"><%# Eval("PrecioBase", "{0:C2}") %></span>
                                    <span style="color: var(--color-text-muted); font-size: 12px;"><%# Dias(Eval("TiempoEstimadoDias")) %></span>
                                </div>
                                <asp:Button ID="btnContratar" runat="server" Text="Contratar este servicio" CommandName="Contratar" CommandArgument='<%# Eval("ServicioId") %>' CssClass="sa-btn-primary" style="padding: 8px 14px; font-size: 13px;" CausesValidation="false" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

            </asp:Panel>

        </div>
    </div>

</asp:Content>
