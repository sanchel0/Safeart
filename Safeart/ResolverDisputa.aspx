<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ResolverDisputa.aspx.cs" Inherits="Safeart.ResolverDisputa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dp-datos { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 10px 20px; margin-bottom: 20px; }
        .dp-dato span { display: block; font-size: 12px; color: var(--color-text-muted); }
        .dp-panel { border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 16px; margin-bottom: 20px; }
        .tl-item { max-width: 78%; border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 12px 14px; margin-bottom: 12px; background-color: var(--color-bg-surface); }
        .tl-cliente { margin-left: auto; }
        .tl-artista { margin-right: auto; }
        .tl-sistema { margin: 0 auto 12px auto; max-width: 90%; border-style: dashed; }
        .tl-fecha { color: var(--color-text-muted); font-size: 12px; margin-left: 8px; }
        .tl-texto { white-space: pre-wrap; font-size: 14px; }
        .tl-archivos a { display: block; font-size: 13px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 900px;">

            <h2 runat="server" class="sa-title">Resolver Disputa</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <asp:Panel ID="pnlContenido" runat="server">

                <div class="dp-datos">
                    <div class="dp-dato"><span runat="server">Pedido Nº</span><strong><asp:Literal ID="litPedido" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Servicio</span><strong><asp:Literal ID="litServicio" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Cliente</span><strong><asp:Literal ID="litCliente" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Artista</span><strong><asp:Literal ID="litArtista" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Etapa</span><strong><asp:Literal ID="litEtapa" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Monto retenido</span><strong><asp:Literal ID="litMonto" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Disputa abierta por</span><strong><asp:Literal ID="litAbiertaPor" runat="server" /></strong></div>
                </div>

                <!-- Disputa pendiente: el admin decide el reparto -->
                <asp:Panel ID="pnlResolver" runat="server" CssClass="dp-panel">
                    <h3 runat="server" style="margin-top: 0;">Dictamen</h3>

                    <asp:Label ID="lblPct" runat="server" Text="Porcentaje del dinero retenido que se reembolsa al cliente (0 a 100). El resto es del artista, menos la comisión de SafeArt." AssociatedControlID="txtPct" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPct" runat="server" CssClass="sa-input" style="max-width: 160px;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPct" runat="server" ControlToValidate="txtPct" ValidationGroup="vgResolver"
                        ErrorMessage="Indique el porcentaje." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="rvPct" runat="server" ControlToValidate="txtPct" ValidationGroup="vgResolver" Type="Double"
                        MinimumValue="0" MaximumValue="100" ErrorMessage="Debe estar entre 0 y 100." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RangeValidator>

                    <div style="margin: 12px 0;">
                        <asp:Button ID="btnCalcular" runat="server" Text="Ver reparto" CssClass="sa-btn-secondary" style="width: auto; padding: 8px 18px;"
                            OnClick="btnCalcular_Click" ValidationGroup="vgResolver" />
                        <asp:Label ID="lblPreview" runat="server" Visible="false" style="display: block; margin-top: 10px; font-weight: 700;"></asp:Label>
                    </div>

                    <asp:Label ID="lblResolucion" runat="server" Text="Resolución (queda visible para ambas partes)" AssociatedControlID="txtResolucion" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtResolucion" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="1000"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvResolucion" runat="server" ControlToValidate="txtResolucion" ValidationGroup="vgResolver"
                        ErrorMessage="La resolución es obligatoria." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>

                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnResolver" runat="server" Text="Confirmar resolución" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;"
    OnClick="btnResolver_Click" ValidationGroup="vgResolver"
    OnClientClick="<%# ScriptConfirmarResolucion %>" />
                    </div>
                </asp:Panel>

                <!-- Disputa ya resuelta: solo lectura -->
                <asp:Panel ID="pnlResultado" runat="server" CssClass="dp-panel" Visible="false">
                    <h3 runat="server" style="margin-top: 0;">Resolución</h3>
                    <asp:Literal ID="litResultado" runat="server" />
                </asp:Panel>

                <h3 runat="server" style="margin: 25px 0 15px 0;">Historial del pedido</h3>

                <asp:Repeater ID="rptLinea" runat="server">
                    <ItemTemplate>
                        <div class='tl-item <%# Eval("Clase") %>'>
                            <div>
                                <strong><%# Server.HtmlEncode((string)Eval("Autor")) %></strong> · <%# Server.HtmlEncode((string)Eval("Titulo")) %>
                                <span class="tl-fecha"><%# Eval("FechaTexto") %></span>
                            </div>
                            <div class="tl-texto"><%# Server.HtmlEncode((string)Eval("Texto")) %></div>
                            <div class="tl-archivos">
                                <asp:Repeater ID="rptArchivos" runat="server" DataSource='<%# Eval("Archivos") %>'>
                                    <ItemTemplate>
                                        <a href='<%# ResolveUrl(Eval("UrlArchivo").ToString()) %>' download='<%# Server.HtmlEncode(Eval("NombreArchivo").ToString()) %>'>
                                            ⬇ <%# Server.HtmlEncode(Eval("NombreArchivo").ToString()) %>
                                        </a>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </asp:Panel>

            <div style="margin-top: 25px;">
                <asp:HyperLink ID="lnkVolver" runat="server" NavigateUrl="~/ListadoDisputas.aspx" CssClass="sa-btn-secondary" style="display: inline-block; width: auto; padding: 10px 20px;">← Volver a Disputas</asp:HyperLink>
            </div>

        </div>
    </div>

</asp:Content>