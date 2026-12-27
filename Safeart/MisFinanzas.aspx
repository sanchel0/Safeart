<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="MisFinanzas.aspx.cs" Inherits="Safeart.MisFinanzas" %>
<%@ Register Src="~/Controls/CtrlExportarXml.ascx" TagPrefix="sa" TagName="CtrlExportarXml" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .mf-resumen { display: flex; gap: 20px; flex-wrap: wrap; margin-bottom: 25px; }
        .mf-box { flex: 1; min-width: 200px; border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 16px; }
        .mf-box span { display: block; font-size: 12px; color: var(--color-text-muted); }
        .mf-box strong { font-size: 22px; }
        .mf-filtros { display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px; }
        .mf-modal { position: fixed; inset: 0; background: rgba(0,0,0,.5); z-index: 1000; overflow-y: auto; padding: 40px 16px; }
        .mf-modal-caja { background: var(--color-bg-surface); max-width: 1000px; margin: 0 auto; border-radius: var(--radius-md); padding: 24px; }
        .mf-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 20px; margin: 20px 0; }
        .mf-card { border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 20px; display: flex; flex-direction: column; background: var(--color-bg-app); }
        .mf-card.actual { border: 2px solid var(--color-primary); }
        .mf-etiqueta { align-self: flex-start; background: var(--color-primary); color: #fff; font-size: 12px; padding: 3px 10px; border-radius: 12px; margin-bottom: 10px; }
        .mf-precio { font-size: 28px; font-weight: 700; margin: 6px 0 12px 0; }
        .mf-card ul { padding-left: 18px; flex: 1; font-size: 14px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Mis Finanzas</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- ===================== CLIENTE ===================== -->
            <asp:Panel ID="pnlCliente" runat="server" Visible="false">

                <div class="mf-resumen">
                    <div class="mf-box">
                        <span runat="server">Fondos en custodia (Escrow)</span>
                        <strong><asp:Literal ID="litCustodia" runat="server" /></strong>
                        <span runat="server" style="margin-top: 6px;">Dinero que pagó y SafeArt retiene hasta que finalice cada pedido.</span>
                    </div>
                </div>

                <div class="mf-filtros">
                    <div style="width: 160px;">
                        <asp:Label ID="lblDesdeCli" runat="server" Text="Desde" AssociatedControlID="txtDesdeCli" CssClass="sa-label"></asp:Label>
                        <asp:TextBox ID="txtDesdeCli" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                    </div>
                    <div style="width: 160px;">
                        <asp:Label ID="lblHastaCli" runat="server" Text="Hasta" AssociatedControlID="txtHastaCli" CssClass="sa-label"></asp:Label>
                        <asp:TextBox ID="txtHastaCli" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnFiltrarCli" runat="server" Text="Filtrar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrarCli_Click" CausesValidation="false" />
                    <asp:Button ID="btnLimpiarCli" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiarCli_Click" CausesValidation="false" />
                    <sa:CtrlExportarXml ID="xmlCli" runat="server" />
                </div>

                <div style="overflow-x: auto;">
                    <asp:GridView ID="gvCliente" runat="server" AutoGenerateColumns="False"
                        AllowPaging="true" PageSize="10" OnPageIndexChanging="gvCliente_PageIndexChanging"
                        CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                        EmptyDataText="No hay movimientos en el período seleccionado.">
                        <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                        <Columns>
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:TemplateField HeaderText="Pedido Nº"><ItemTemplate>#<%# Eval("PedidoId") %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Servicio"><ItemTemplate><%# Server.HtmlEncode((string)Eval("Concepto")) %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Movimiento">
                                <ItemTemplate><%# Server.HtmlEncode(Traducir((string)Eval("TipoTexto"))) %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Medio de pago"><ItemTemplate><%# Medio(Eval("MedioPago")) %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Monto"><ItemTemplate><%# FormatoMonto(Eval("Monto")) %></ItemTemplate></asp:TemplateField>
                            <asp:TemplateField HeaderText="Comprobante">
                                <ItemTemplate><%# BotonComprobante(Container.DataItem) %></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

            </asp:Panel>

            <!-- ===================== ARTISTA ===================== -->
            <asp:Panel ID="pnlArtista" runat="server" Visible="false">

                <div class="mf-resumen">
                    <div runat="server" class="mf-box">
                        <span runat="server">Plan actual</span>
                        <strong><asp:Literal ID="litPlan" runat="server" /></strong>
                    </div>
                    <div runat="server" class="mf-box">
                        <span runat="server">Vence</span>
                        <strong><asp:Literal ID="litVence" runat="server" /></strong>
                    </div>
                    <div runat="server" class="mf-box">
                        <span runat="server">Días restantes</span>
                        <strong><asp:Literal ID="litDias" runat="server" /></strong>
                    </div>
                </div>

                <div style="margin-bottom: 25px; display: flex; gap: 10px; flex-wrap: wrap; align-items: center;">
                    <asp:Button ID="btnPlanes" runat="server" Text="Ver planes" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnPlanes_Click" CausesValidation="false" />
                    <asp:Button ID="btnCancelarSub" runat="server" Text="Cancelar suscripción" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnCancelarSub_Click" CausesValidation="false" Visible="false" />
                    <asp:Label ID="lblBaja" runat="server" Visible="false"></asp:Label>
                </div>

                <asp:Panel ID="pnlCancelar" runat="server" CssClass="mf-modal" Visible="false">
                    <div class="mf-modal-caja" style="max-width: 500px;">
                        <h3 runat="server" style="margin-top: 0;">Cancelar suscripción</h3>
                        <p><asp:Literal ID="litCancelar" runat="server" /></p>
                        <div style="display: flex; gap: 10px; flex-wrap: wrap;">
                            <asp:Button ID="btnConfirmarCancelar" runat="server" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarCancelar_Click" CausesValidation="false" />
                            <asp:Button ID="btnVolverCancelar" runat="server" Text="Volver" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnVolverCancelar_Click" CausesValidation="false" />
                        </div>
                    </div>
                </asp:Panel>

                <!-- Modal con las tarjetas de planes -->
                <asp:Panel ID="pnlModal" runat="server" CssClass="mf-modal" Visible="false">
                    <div class="mf-modal-caja">
                        <h3 runat="server" style="margin-top: 0;">Elegí tu plan</h3>
                        <p runat="server" style="color: var(--color-text-muted); font-size: 13px;">Mientras tengas una suscripción vigente no podés renovar ni cambiar de plan.</p>

                        <div class="mf-cards">
                            <asp:Repeater ID="rptPlanes" runat="server">
                                <ItemTemplate>
                                    <div class='mf-card <%# EsActual(Eval("PlanSuscripcionId")) ? "actual" : "" %>'>
                                        <%# EsActual(Eval("PlanSuscripcionId")) ? "<div class='mf-etiqueta'>" + Server.HtmlEncode(Traducir("Tu plan actual")) + "</div>" : "" %>
                                        <div style="font-weight: 700; font-size: 18px;"><%# Server.HtmlEncode(Traducir((string)Eval("Nombre"))) %></div>
                                        <div class="mf-precio"><%# ((decimal)Eval("PrecioMensual")).ToString("C2") %><span style="font-size: 13px; font-weight: 400;"><%# Traducir(" / mes") %></span></div>
                                        <ul><%# Beneficios(Eval("Descripcion")) %></ul>

                                        <span visible='<%# (decimal)Eval("PrecioMensual") == 0 %>' runat="server"
                                              style="color: var(--color-text-muted); font-size: 13px; font-style: italic;">
                                            <%# Traducir("Plan base por defecto") %>
                                        </span>

                                        <asp:HyperLink ID="lnkElegir" runat="server"
    NavigateUrl='<%# "PagarSuscripcion.aspx?planId=" + Eval("PlanSuscripcionId") %>'
    Text='<%# Traducir("Seleccionar y Pagar") %>'
    Visible='<%# (decimal)Eval("PrecioMensual") > 0 && !TieneVigente %>'
    CssClass="sa-btn-primary" />
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>

                        <asp:Button ID="btnCerrarModal" runat="server" Text="Cerrar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnCerrarModal_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>

                <!-- Pestañas -->
                <div style="display: flex; gap: 10px; margin-bottom: 20px;">
                    <asp:Button ID="btnTabIngresos" runat="server" Text="Ingresos por pedidos" OnClick="btnTabIngresos_Click" CausesValidation="false" style="width: auto; padding: 10px 20px;" />
                    <asp:Button ID="btnTabSubs" runat="server" Text="Pagos de suscripción" OnClick="btnTabSubs_Click" CausesValidation="false" style="width: auto; padding: 10px 20px;" />

                    <!-- Botón de Reportes condicionado -->
                    <asp:Button ID="btnReportesArtista" runat="server" Text="Ver Reportes" 
                        CssClass="sa-btn-secondary" 
                        style="width: auto; padding: 10px 20px;" 
                        OnClick="btnReportesArtista_Click" CausesValidation="false" />
                </div>

                <!-- Pestaña 1: ingresos -->
                <asp:Panel ID="pnlIngresos" runat="server">
                    <div class="mf-filtros">
                        <div style="width: 160px;">
                            <asp:Label ID="lblDesdeIng" runat="server" Text="Desde" AssociatedControlID="txtDesdeIng" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtDesdeIng" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                        </div>
                        <div style="width: 160px;">
                            <asp:Label ID="lblHastaIng" runat="server" Text="Hasta" AssociatedControlID="txtHastaIng" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtHastaIng" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnFiltrarIng" runat="server" Text="Filtrar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrarIng_Click" CausesValidation="false" />
                        <asp:Button ID="btnLimpiarIng" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiarIng_Click" CausesValidation="false" />
                        <sa:CtrlExportarXml ID="xmlIng" runat="server" />
                    </div>

                    <p><strong runat="server">Total neto cobrado en el período:</strong> <asp:Literal ID="litTotalNeto" runat="server" /></p>

                    <div style="overflow-x: auto;">
                        <asp:GridView ID="gvIngresos" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvIngresos_PageIndexChanging"
                            CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                            EmptyDataText="No hay cobros en el período seleccionado.">
                            <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                            <Columns>
                                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                                <asp:TemplateField HeaderText="Pedido Nº"><ItemTemplate>#<%# Eval("PedidoId") %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Servicio"><ItemTemplate><%# Server.HtmlEncode((string)Eval("Concepto")) %></ItemTemplate></asp:TemplateField>
                                <asp:BoundField DataField="MontoBruto" HeaderText="Monto total" DataFormatString="{0:C2}" />
                                <asp:BoundField DataField="Comision" HeaderText="Comisión descontada" DataFormatString="{0:C2}" />
                                <asp:TemplateField HeaderText="Neto liberado"><ItemTemplate><%# FormatoMonto(Eval("Monto")) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Comprobante">
                                    <ItemTemplate><%# BotonComprobante(Container.DataItem) %></ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <!-- Pestaña 2: suscripciones -->
                <asp:Panel ID="pnlSubs" runat="server" Visible="false">
                    <div class="mf-filtros">
                        <div style="width: 160px;">
                            <asp:Label ID="lblDesdeSub" runat="server" Text="Desde" AssociatedControlID="txtDesdeSub" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtDesdeSub" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                        </div>
                        <div style="width: 160px;">
                            <asp:Label ID="lblHastaSub" runat="server" Text="Hasta" AssociatedControlID="txtHastaSub" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtHastaSub" runat="server" CssClass="sa-input" TextMode="Date"></asp:TextBox>
                        </div>
                        <asp:Button ID="btnFiltrarSub" runat="server" Text="Filtrar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrarSub_Click" CausesValidation="false" />
                        <asp:Button ID="btnLimpiarSub" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiarSub_Click" CausesValidation="false" />
                        <sa:CtrlExportarXml ID="xmlSub" runat="server" />
                    </div>

                    <div style="overflow-x: auto;">
                        <asp:GridView ID="gvSubs" runat="server" AutoGenerateColumns="False"
                            AllowPaging="true" PageSize="10" OnPageIndexChanging="gvSubs_PageIndexChanging"
                            CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                            EmptyDataText="No hay pagos de suscripción en el período seleccionado.">
                            <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                            <Columns>
                                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                                <asp:TemplateField HeaderText="Plan"><ItemTemplate><%# Server.HtmlEncode((string)Eval("Concepto")) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Vigencia"><ItemTemplate><%# Vigencia(Container.DataItem) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Estado"><ItemTemplate><%# EstadoSub(Container.DataItem) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Medio de pago"><ItemTemplate><%# Medio(Eval("MedioPago")) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Monto"><ItemTemplate><%# FormatoMonto(Eval("Monto")) %></ItemTemplate></asp:TemplateField>
                                <asp:TemplateField HeaderText="Comprobante">
                                    <ItemTemplate><%# BotonComprobante(Container.DataItem) %></ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>

            </asp:Panel>

        </div>
    </div>

</asp:Content>