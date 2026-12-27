<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AuditoriaEventos.aspx.cs" MasterPageFile="~/Site1.master" Inherits="Safeart.AuditoriaEventos" %>
<%@ Register Src="~/Controls/CtrlExportarXml.ascx" TagPrefix="sa" TagName="CtrlExportarXml" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .sa-grid {
            width: 100%;
            border-collapse: collapse;
            background-color: white;
            font-size: 14px;
        }
        .sa-grid th {
            background-color: #f3f4f8;
            padding: 10px 14px;
            text-align: left;
            white-space: nowrap;
            border-bottom: 2px solid var(--color-border);
        }
        .sa-grid td {
            padding: 10px 14px;
            border-bottom: 1px solid var(--color-border);
            vertical-align: top;
        }
        .sa-grid tr:hover td {
            background-color: #fafafe;
        }
        /* Operación: columna 6 (ID, Usuario, Fecha, Hora, Módulo, Operación, Criticidad) */
        .sa-grid td:nth-child(6) {
            min-width: 320px;
            max-width: 480px;
            word-break: break-word;
        }
        /* Que fecha, hora y criticidad no se partan */
        .sa-grid td:nth-child(3),
        .sa-grid td:nth-child(4),
        .sa-grid td:nth-child(7) {
            white-space: nowrap;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 30px;">
        <div class="sa-card sa-card-large" style="max-width: 1100px;">
            
            <h2 runat="server" class="sa-title">Auditoría de Eventos del Sistema</h2>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblMensaje" runat="server" Visible="false" />

            <!-- Formulario de Filtros en Grid -->
            <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 15px; margin-bottom: 20px;">
                
                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblUsername" runat="server" Text="Usuario:" CssClass="sa-label" />
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="sa-input" placeholder="Buscar por username.." />
                </div>

                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblFechaInicio" runat="server" Text="Fecha Inicio:" CssClass="sa-label" />
                    <asp:TextBox ID="dtpInicio" runat="server" TextMode="Date" CssClass="sa-input" />
                </div>

                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblFechaFin" runat="server" Text="Fecha Fin:" CssClass="sa-label" />
                    <asp:TextBox ID="dtpFin" runat="server" TextMode="Date" CssClass="sa-input" />
                </div>

                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblModulo" runat="server" Text="Módulo:" CssClass="sa-label" />
                    <asp:DropDownList ID="cboModulo" runat="server" CssClass="sa-input" />
                </div>

                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblOperacion" runat="server" Text="Operación:" CssClass="sa-label" />
                    <asp:DropDownList ID="cboOperacion" runat="server" CssClass="sa-input" />
                </div>

                <div class="sa-form-group" style="margin-bottom: 0;">
                    <asp:Label ID="lblCriticidad" runat="server" Text="Criticidad:" CssClass="sa-label" />
                    <asp:DropDownList ID="cboCriticidad" runat="server" CssClass="sa-input" />
                </div>

            </div>

            <!-- Botonera de Filtros -->
            <div style="display: flex; gap: 10px; margin-bottom: 25px; justify-content: flex-end; flex-wrap: wrap;">
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar Filtros" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnLimpiar_Click" CausesValidation="false" />
                <asp:Button ID="btnAplicar" runat="server" Text="Aplicar Filtros" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnAplicar_Click" />
            </div>

            <!-- Grilla de Eventos -->
            <div style="overflow-x: auto; margin-bottom: 25px;">
                <asp:GridView ID="dgvEventos" runat="server" AutoGenerateColumns="True"
                    AllowPaging="true" PageSize="15" OnPageIndexChanging="dgvEventos_PageIndexChanging"
                    OnRowCreated="dgvEventos_RowCreated"
                    CssClass="sa-grid" style="width: 100%; border-collapse: collapse; background-color: white;"
                    EmptyDataText="No hay eventos disponibles para los filtros seleccionados.">
                    <PagerStyle HorizontalAlign="Center" CssClass="grid-pager" />
                </asp:GridView>
            </div>

            <!-- Exportación XML -->
            <div style="border-top: 1px solid var(--color-border); padding-top: 20px; display: flex; justify-content: flex-start; align-items: center; flex-wrap: wrap; gap: 15px;">
                <sa:CtrlExportarXml ID="xmlEventos" runat="server" />
            </div>
            <%--<div style="border-top: 1px solid var(--color-border); padding-top: 20px; display: flex; justify-content: flex-start; align-items: center; flex-wrap: wrap; gap: 15px;">
                <asp:Button ID="btnExportXML" runat="server" OnClick="btnExportarXML_Click" Text="Exportar Resultados a XML" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" CausesValidation="false" />
            </div>--%>

            <!-- Botón Salir -->
            <div style="margin-top: 30px; text-align: left;">
                <asp:Button ID="btnSalir" runat="server" Text="← Volver al Menú" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnSalir_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>