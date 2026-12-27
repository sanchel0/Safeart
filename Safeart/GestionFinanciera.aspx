<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="GestionFinanciera.aspx.cs" Inherits="Safeart.GestionFinanciera" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="dv" %>
<%@ Register Src="~/Controls/CtrlComision.ascx" TagPrefix="sa" TagName="CtrlComision" %>
<%@ Register Src="~/Controls/CtrlExportarXml.ascx" TagPrefix="sa" TagName="CtrlExportarXml" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Estilos específicos complementarios para el panel financiero */
        .sa-financial-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
            margin-bottom: 25px;
        }
        .sa-kpi-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 20px;
            margin-bottom: 25px;
        }
        .sa-kpi-card {
            background-color: var(--color-bg-surface);
            border: 1px solid var(--color-border);
            border-left: 5px solid var(--color-accent);
            border-radius: var(--radius-md);
            padding: 20px;
            box-shadow: var(--shadow-card);
        }
        .sa-kpi-title {
            margin: 0 0 8px 0;
            color: var(--color-text-muted);
            font-size: 13px;
            text-transform: uppercase;
            font-weight: 600;
        }
        .sa-kpi-value {
            font-size: 22px;
            font-weight: 700;
            color: var(--color-primary);
        }
        @media (max-width: 768px) {
            .sa-financial-grid, .sa-kpi-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div style="max-width: 1100px; margin: 0 auto; padding: 10px;">
        
        <!-- Encabezado de la Sección -->
        <div style="display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid var(--color-border); padding-bottom: 15px; margin-bottom: 25px;">
            <div>
                <h2 runat="server" style="color: var(--color-primary); margin: 0 0 5px 0; font-size: 24px;">Panel de Control Financiero</h2>
                <p runat="server" style="color: var(--color-text-muted); margin: 0;">Centro de mando contable, métricas de escrow, comisiones y reportes globales.</p>
            </div>
            <div>
                <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú" CssClass="sa-btn-secondary" style="width: auto; padding: 8px 16px;" OnClick="btnVolver_Click" CausesValidation="false" />
            </div>
        </div>

        <!-- Alertas del Sistema -->
        <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
        <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

        <!-- BLOQUE 1: ACCIONES RÁPIDAS Y CONFIGURACIÓN GLOBAL -->
        <div class="sa-financial-grid">
            
            <!-- Tarjeta Comisión Global -->
            <sa:CtrlComision ID="ctrlComision" runat="server" />
            <%--<div class="sa-card" style="max-width: none;">
                <h3 style="color: var(--color-primary); margin-top: 0;">Comisión Global Vigente</h3>
                <p style="color: var(--color-text-muted);">Porcentaje actual retenido por la plataforma en transacciones exitosas.</p>
                
                <div style="font-size: 28px; font-weight: 800; color: var(--color-accent); margin: 15px 0;">
                    <asp:Literal ID="litComisionActual" runat="server" Text="--" /> %
                </div>
                
                <hr style="border: 0; border-top: 1px solid var(--color-border); margin: 15px 0;" />
                
                <div style="display: flex; gap: 10px; align-items: center;">
                    <asp:TextBox ID="txtNuevoPorcentaje" runat="server" placeholder="Nuevo %" CssClass="sa-input" style="width: 120px;" />
                    <asp:Button ID="btnActualizarComision" runat="server" Text="Actualizar Comisión" CssClass="sa-btn-primary" style="width: auto;" OnClick="btnActualizarComision_Click" />
                </div>
            </div>--%>

            <!-- Tarjeta Enlace a Planes de Suscripción -->
            <div class="sa-card" style="max-width: none; display: flex; flex-direction: column; justify-content: space-between;">
                <div>
                    <h3 runat="server" style="color: var(--color-primary); margin-top: 0;">Planes de Suscripción</h3>
                    <p runat="server" style="color: var(--color-text-muted);">Administre los planes y membresías disponibles para los artistas dentro de la plataforma.</p>
                </div>
                <div style="margin-top: 20px;">
                    <asp:Button ID="btnIrAPlanes" runat="server" Text="Gestionar Planes de Suscripción" CssClass="sa-btn-secondary" style="width: auto;" OnClick="btnIrAPlanes_Click" CausesValidation="false" />
                </div>
            </div>

        </div>

        <!-- BLOQUE 2: FILTROS DE ANALÍTICA Y REPORTES -->
        <div class="sa-card" style="max-width: none; margin-bottom: 25px;">
            <h3 runat="server" style="color: var(--color-primary); margin-top: 0;">Filtro por Rango de Fechas</h3>
            <div style="display: flex; gap: 15px; align-items: flex-end; flex-wrap: wrap; margin-top: 15px;">
                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblDesde" runat="server" Text="Desde:" AssociatedControlID="txtFechaDesde" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtFechaDesde" runat="server" TextMode="Date" CssClass="sa-input" />
                </div>
                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblHasta" runat="server" Text="Hasta:" AssociatedControlID="txtFechaHasta" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtFechaHasta" runat="server" TextMode="Date" CssClass="sa-input" />
                </div>
                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblTipo" runat="server" Text="Tipo de ingreso:" AssociatedControlID="ddlTipoIngreso" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlTipoIngreso" runat="server" CssClass="sa-input">
                        <asp:ListItem Value="" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="Suscripcion"></asp:ListItem>
                        <asp:ListItem Value="Comision"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div style="display: flex; gap: 10px;">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Calcular Métricas" CssClass="sa-btn-primary" style="width: auto;" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnExportar" runat="server" Text="Descargar Reporte Gráfico" CssClass="sa-btn-secondary" style="width: auto; background-color: #0d9488;" OnClick="btnExportar_Click" />
                    <sa:CtrlExportarXml ID="xmlIngresos" runat="server" />
                </div>
            </div>
        </div>

        <!-- BLOQUE 3: MÉTRICAS EN PANTALLA (KPIs FINANCIEROS) -->
        <div class="sa-kpi-grid">
            <div class="sa-kpi-card" style="border-left-color: #8120AD;">
                <h4 runat="server" class="sa-kpi-title">Ingresos por comisiones</h4>
                <div class="sa-kpi-value"><asp:Literal ID="litGananciaComisiones" runat="server" Text="$0,00" /></div>
            </div>
            <div class="sa-kpi-card" style="border-left-color: #3b82f6;">
                <h4 runat="server" class="sa-kpi-title">Ingresos por suscripciones</h4>
                <div class="sa-kpi-value"><asp:Literal ID="litIngresoSubs" runat="server" Text="$0,00" /></div>
            </div>
            <div class="sa-kpi-card" style="border-left-color: #10b981;">
                <h4 runat="server" class="sa-kpi-title">Total de ingresos</h4>
                <div class="sa-kpi-value"><asp:Literal ID="litTotalIngresosKpi" runat="server" Text="$0,00" /></div>
            </div>
            <div class="sa-kpi-card" style="border-left-color: #f59e0b;">
                <h4 runat="server" class="sa-kpi-title">Fondos retenidos (Escrow)</h4>
                <div class="sa-kpi-value"><asp:Literal ID="litFondosEscrow" runat="server" Text="$0,00" /></div>
            </div>
        </div>
        
        <div class="sa-card" style="max-width: none; margin-bottom: 25px;">
            <h3 runat="server" style="color: var(--color-primary); margin-top: 0;">Ingresos de la plataforma</h3>
            <p><strong runat="server">Total del período (según filtro):</strong> <asp:Literal ID="litTotalIngresos" runat="server" Text="$0,00" /></p>
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvIngresos" runat="server" AutoGenerateColumns="False"
                    AllowPaging="true" PageSize="10" OnPageIndexChanging="gvIngresos_PageIndexChanging"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse; background-color: white;"
                    EmptyDataText="No hay ingresos en el período seleccionado.">
                    <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                    <Columns>
                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:TemplateField HeaderText="Tipo"><ItemTemplate><%# TextoTipo(Eval("Tipo")) %></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Detalle"><ItemTemplate><%# Server.HtmlEncode((string)Eval("Detalle")) %></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Artista"><ItemTemplate><%# Server.HtmlEncode((string)Eval("Usuario")) %></ItemTemplate></asp:TemplateField>
<%--                        <asp:TemplateField HeaderText="Pedido Nº"><ItemTemplate><%# Eval("PedidoId") == null ? "—" : "#" + Eval("PedidoId") %></ItemTemplate></asp:TemplateField>--%>
                        <asp:BoundField DataField="Monto" HeaderText="Monto" DataFormatString="{0:C2}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="sa-card" style="max-width: none; margin-bottom: 25px;">
            <h3 runat="server" style="color: var(--color-primary); margin-top: 0;">Evolución de ingresos</h3>
            <div style="overflow-x: auto; text-align: center;">
                <dv:Chart ID="chartEvolucion" runat="server" Width="1000px" Height="380px" BackColor="White">
                    <Series>
                        <dv:Series Name="Comisiones" ChartType="Line" Color="#8120AD" BorderWidth="3" MarkerStyle="Circle" />
                        <dv:Series Name="Suscripciones" ChartType="Line" Color="#3b82f6" BorderWidth="3" MarkerStyle="Circle" />
                    </Series>
                    <Legends><dv:Legend Name="Leyenda" Docking="Bottom" /></Legends>
                    <ChartAreas>
                        <dv:ChartArea Name="Main">
                            <AxisX LabelStyle-ForeColor="#18224B" />
                            <AxisY LabelStyle-ForeColor="#18224B" LabelStyle-Format="N0" />
                        </dv:ChartArea>
                    </ChartAreas>
                </dv:Chart>
            </div>
        </div>

    </div>

</asp:Content>