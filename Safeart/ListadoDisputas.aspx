<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoDisputas.aspx.cs" Inherits="Safeart.ListadoDisputas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Disputas</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <div style="width: 220px; margin-bottom: 20px;">
                <asp:Label ID="lblVista" runat="server" Text="Mostrar" AssociatedControlID="ddlVista" CssClass="sa-label"></asp:Label>
                <asp:DropDownList ID="ddlVista" runat="server" CssClass="sa-input" AutoPostBack="true" OnSelectedIndexChanged="ddlVista_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <div style="overflow-x: auto;">
                <asp:GridView ID="gvDisputas" runat="server" AutoGenerateColumns="False"
                    AllowPaging="true" PageSize="10" OnPageIndexChanging="gvDisputas_PageIndexChanging"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                    EmptyDataText="No hay disputas para mostrar.">
                    <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                    <Columns>
                        <asp:BoundField DataField="PedidoId" HeaderText="Pedido Nº" />
                        <asp:BoundField DataField="TituloServicio" HeaderText="Servicio" />
                        <asp:BoundField DataField="ClienteUsername" HeaderText="Cliente" />
                        <asp:BoundField DataField="ArtistaUsername" HeaderText="Artista" />
                        <asp:BoundField DataField="AbiertaPorUsername" HeaderText="Abierta por" />
                        <asp:BoundField DataField="FechaApertura" HeaderText="Apertura" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="MontoTotal" HeaderText="Monto" DataFormatString="{0:C2}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <%# (bool)Eval("Resuelta")
                                    ? Server.HtmlEncode(Traducir("Resuelta"))
                                    : "<strong style='color:#DC2626;'>" + Server.HtmlEncode(Traducir("Abierta")) + "</strong>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkVer" runat="server" CssClass="sa-btn-secondary"
                                    Text='<%# (bool)Eval("Resuelta") ? Traducir("Ver") : Traducir("Resolver") %>'
                                    NavigateUrl='<%# "~/ResolverDisputa.aspx?id=" + Eval("PedidoId") %>'
                                    style="padding: 6px 14px; font-size: 12px; width: auto; display: inline-block;"></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>

</asp:Content>