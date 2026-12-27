<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="Reportes.aspx.cs" Inherits="Safeart.Reportes" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="dv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .rep-wrap {
            border: 1px solid #E2E8F0;
            border-radius: 10px;
            overflow-x: auto;
            background-color: #FFFFFF;
        }
        .rep-tabla {
            width: 100%;
            border-collapse: collapse;
            font-size: 0.95rem;
        }
        .rep-tabla th,
        .rep-tabla td {
            padding: 11px 14px;
            border-bottom: 1px solid #E2E8F0;
            border-right: 1px solid #E2E8F0;
            color: #18224B;
            vertical-align: middle;
        }
        .rep-tabla th:last-child,
        .rep-tabla td:last-child {
            border-right: none;
        }
        .rep-tabla tr:last-child td {
            border-bottom: none;
        }
        .rep-tabla th {
            background-color: #F8FAFC;
            font-weight: 700;
            text-align: left;
        }
        .rep-tabla tr:hover td {
            background-color: #F8FAFC;
        }
        .rep-col-num {
            text-align: right !important;
            width: 110px;
            white-space: nowrap;
        }
        .rep-col-pos {
            text-align: center !important;
            width: 55px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card sa-card-large">

            <h2 runat="server" class="sa-title">Reporte de servicios</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblInfo" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <p style="color: var(--color-text-muted); text-align: center; margin-top: 0; margin-bottom: 20px;">
                <asp:Label ID="lblSubtitulo" runat="server"></asp:Label>
            </p>

            <%-- Tarjetas KPI resumen --%>
            <asp:Panel ID="pnlResumen" runat="server" Visible="false" style="display: flex; gap: 12px; flex-wrap: wrap; margin-bottom: 24px;">
                <div style="flex: 1; min-width: 180px; border: 1px solid #E2E8F0; border-radius: 10px; padding: 14px; background: #F8FAFC;">
                    <span style="display: block; font-size: 0.85rem; color: var(--color-text-muted);"><asp:Literal ID="litKpiTotalTitulo" runat="server" /></span>
                    <strong style="font-size: 1.4rem; color: #18224B;"><asp:Label ID="lblTotalPedidos" runat="server"></asp:Label></strong>
                </div>

                <div style="flex: 2; min-width: 220px; border: 1px solid #E2E8F0; border-radius: 10px; padding: 14px; background: #F8FAFC;">
                    <span style="display: block; font-size: 0.85rem; color: var(--color-text-muted);"><asp:Literal ID="litKpiTopTitulo" runat="server" /></span>
                    <strong style="font-size: 1.15rem; color: #8120AD;"><asp:Label ID="lblServicioTop" runat="server"></asp:Label></strong>
                </div>

                <div style="flex: 1; min-width: 180px; border: 1px solid #E2E8F0; border-radius: 10px; padding: 14px; background: #F8FAFC;">
                    <span style="display: block; font-size: 0.85rem; color: var(--color-text-muted);"><asp:Literal ID="litKpiServiciosTitulo" runat="server" /></span>
                    <strong style="font-size: 1.4rem; color: #18224B;"><asp:Label ID="lblCantidadServicios" runat="server"></asp:Label></strong>
                </div>
            </asp:Panel>

            <%-- Gráfico --%>
            <asp:Panel ID="pnlGrafico" runat="server" style="overflow-x: auto; display: flex; justify-content: center;">
                <dv:Chart ID="chartServicios" runat="server" Width="800px" Height="400px" BackColor="White" Palette="None">
                    <Series>
                        <dv:Series Name="Pedidos" ChartType="Bar" Color="#8120AD" IsValueShownAsLabel="true" LabelForeColor="#18224B" Font="Segoe UI, 10pt, style=Bold" />
                    </Series>
                    <ChartAreas>
                        <dv:ChartArea Name="Main">
                            <AxisX Interval="1" IsReversed="true" LineColor="#CBD5E1">
                                <MajorGrid Enabled="false" />
                                <LabelStyle ForeColor="#18224B" Font="Segoe UI, 10pt, style=Bold" />
                            </AxisX>
                            <AxisY Title="Cantidad de pedidos" Interval="1" Minimum="0" LineColor="#CBD5E1" TitleForeColor="#18224B" TitleFont="Segoe UI, 10pt, style=Bold">
                                <MajorGrid LineColor="#E2E8F0" LineDashStyle="Dash" />
                                <LabelStyle ForeColor="#18224B" Font="Segoe UI, 10pt, style=Bold" Format="0" />
                            </AxisY>
                        </dv:ChartArea>
                    </ChartAreas>
                </dv:Chart>
            </asp:Panel>

            <%-- Tabla detalle --%>
            <asp:Panel ID="pnlTabla" runat="server" Visible="false" style="margin-top: 24px;">
                <div class="rep-wrap">
                    <asp:GridView ID="gvDetalle" runat="server" 
                        AutoGenerateColumns="false" 
                        CssClass="rep-tabla" 
                        GridLines="None" 
                        UseAccessibleHeader="true">
                        <Columns>
                            <asp:BoundField DataField="Posicion" HeaderText="#">
                                <HeaderStyle CssClass="rep-col-pos" />
                                <ItemStyle CssClass="rep-col-pos" />
                            </asp:BoundField>
                
                            <asp:BoundField DataField="Titulo" HeaderText="Servicio" />
                
                            <asp:BoundField DataField="CantidadPedidos" HeaderText="Pedidos">
                                <HeaderStyle CssClass="rep-col-num" />
                                <ItemStyle CssClass="rep-col-num" />
                            </asp:BoundField>
                
                            <asp:BoundField DataField="Porcentaje" HeaderText="% del total" DataFormatString="{0:N1}%">
                                <HeaderStyle CssClass="rep-col-num" />
                                <ItemStyle CssClass="rep-col-num" />
                            </asp:BoundField>
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <div class="sa-form-group" style="margin-top: 25px; display: flex; gap: 12px; flex-wrap: wrap;">
                <asp:Button ID="btnDescargar" runat="server" Text="Descargar gráfico"
                    CssClass="sa-btn-primary" Style="flex: 1; min-width: 200px;" OnClick="btnDescargar_Click" />
                <asp:Button ID="btnVolver" runat="server" Text="Volver"
                    CssClass="sa-btn-secondary" Style="flex: 1; min-width: 200px;" OnClick="btnVolver_Click" />
            </div>

        </div>
    </div>

</asp:Content>