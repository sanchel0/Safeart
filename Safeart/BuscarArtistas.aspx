<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="BuscarArtistas.aspx.cs" Inherits="Safeart.BuscarArtistas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Buscar Artistas</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <!-- Buscador -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 25px;">
                <div style="flex: 1; min-width: 220px;">
                    <asp:Label ID="lblBuscar" runat="server" Text="Artista" AssociatedControlID="txtBuscar" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                </div>
                <div>
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnBuscar_Click" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <!-- Sin resultados -->
            <asp:Panel ID="pnlVacio" runat="server" Visible="false">
                <p runat="server" style="text-align: center; color: var(--color-text-muted); padding: 30px 0;">No existen artistas que coincidan con los criterios de búsqueda ingresados.</p>
            </asp:Panel>

            <!-- Resultados -->
            <div style="display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 20px;">
                <asp:Repeater ID="rptArtistas" runat="server">
                    <ItemTemplate>
                        <div style="background-color: var(--color-bg-surface); border: 1px solid var(--color-border); border-radius: var(--radius-md); box-shadow: var(--shadow-card); padding: 16px; text-align: center;">
                            <div style="font-weight: 700; color: var(--color-primary);">
                                <%# Server.HtmlEncode(Eval("Nombre").ToString() + " " + Eval("Apellido").ToString()) %>
                            </div>
                            <div style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 14px;">
                                @<%# Server.HtmlEncode(Eval("Username").ToString()) %>
                            </div>
                            <!-- Enlace directo al perfil (sin postback) -->
                            <a href='PerfilArtista.aspx?id=<%# Eval("ID") %>'
                               style="display: inline-block; padding: 6px 16px; background-color: var(--color-primary); color: #FFFFFF; text-decoration: none; border-radius: var(--radius-sm); font-weight: 700; font-size: 12px;"><%= Traducir("Ver Perfil") %></a>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

        </div>
    </div>

</asp:Content>
