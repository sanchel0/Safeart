<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="MisPedidos.aspx.cs" Inherits="Safeart.MisPedidos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1100px;">

            <h2 runat="server" class="sa-title">Mis Pedidos</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Filtros -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px;">
                <div style="width: 200px;">
                    <asp:Label ID="lblVista" runat="server" Text="Ver" AssociatedControlID="ddlVista" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlVista" runat="server" CssClass="sa-input" AutoPostBack="true" OnSelectedIndexChanged="ddlVista_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div style="width: 160px;">
                    <asp:Label ID="lblDesde" runat="server" Text="Desde" AssociatedControlID="txtDesde" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtDesde" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                </div>
                <div style="width: 160px;">
                    <asp:Label ID="lblHasta" runat="server" Text="Hasta" AssociatedControlID="txtHasta" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtHasta" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                </div>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" CausesValidation="false" />
                </div>
                <div>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>
            </div>

            <asp:Label ID="lblAyudaFechas" runat="server" Visible="false" CssClass="sa-label"
                Text="En la vista 'En curso' se muestran todos los pedidos activos, sin límite de fechas."></asp:Label>

            <!-- Una sola grilla, paginada en el servidor -->
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvPedidos" runat="server" AutoGenerateColumns="False"
                    AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                    OnPageIndexChanging="gvPedidos_PageIndexChanging"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                    EmptyDataText="No hay pedidos para mostrar con los filtros seleccionados.">
                    <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                    <Columns>
                        <asp:BoundField DataField="TituloServicio" HeaderText="Servicio" />
                        <asp:TemplateField HeaderText="Contraparte">
                            <ItemTemplate><%# Server.HtmlEncode(Contraparte(Container.DataItem)) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FechaCreacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate><%# TextoEstado(Container.DataItem) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Etapa">
                            <ItemTemplate><%# TextoEtapa(Container.DataItem) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Solicitud">
                            <ItemTemplate><%# Server.HtmlEncode(Resumen(Container.DataItem)) %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Situación">
                            <ItemTemplate>
                                <%# Situacion(Container.DataItem) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkDetalle" runat="server" Text="Ver detalle" CssClass="sa-btn-secondary"
                                    NavigateUrl='<%# "~/DetallePedido.aspx?id=" + Eval("PedidoId") %>'
                                    style="padding: 6px 14px; font-size: 12px; width: auto; display: inline-block;"></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>

</asp:Content>