<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Reparacion.aspx.cs" Inherits="Safeart.Reparacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* ---------- Archivo / acciones ---------- */
        .sa-file-group {
            display: flex;
            flex-direction: column;
            gap: 8px;
        }

        .sa-file-input {
            padding: 8px;
            border: 1px dashed var(--color-border-dark);
            border-radius: var(--radius-sm);
            background-color: var(--color-bg-app);
            width: 100%;
            font-size: 13px;
        }

        .sa-action-grid {
            display: flex;
            flex-direction: column;
            gap: 12px;
            margin-top: 20px;
        }

        /* ---------- Sección de inconsistencias ---------- */
        .sa-section-title {
            color: var(--color-primary);
            font-size: 15px;
            font-weight: 700;
            margin: 0 0 6px 0;
        }

        .sa-summary {
            color: var(--color-text-muted);
            font-size: 13px;
            margin-bottom: 10px;
        }

        .sa-grid-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid var(--color-border);
            border-radius: var(--radius-md);
            margin-bottom: 20px;
            background-color: var(--color-bg-surface);
        }

        .sa-grid {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
        }

            .sa-grid th {
                text-align: left;
                padding: 10px 12px;
                background-color: var(--color-primary);
                color: #FFFFFF;
                font-weight: 700;
                white-space: nowrap;
            }

            .sa-grid td {
                padding: 9px 12px;
                border-bottom: 1px solid var(--color-border);
                color: var(--color-text-main);
            }

            .sa-grid tr:nth-child(even) td {
                background-color: var(--color-bg-app);
            }

            .sa-grid tr:hover td {
                background-color: var(--color-accent-light);
            }

        /* Etiquetas por tipo de inconsistencia */
        .sa-grid td.sa-tipo-add {
            color: var(--color-success-text);
            font-weight: 700;
        }

        .sa-grid td.sa-tipo-update {
            color: #B26A00;
            font-weight: 700;
        }

        .sa-grid td.sa-tipo-delete,
        .sa-grid td.sa-tipo-missing {
            color: var(--color-danger-text);
            font-weight: 700;
        }

        /* Paginado */
        .sa-grid tr.sa-grid-pager td,
        .sa-grid tr.sa-grid-pager:hover td {
            background-color: var(--color-bg-surface);
            border-bottom: none;
            border-top: 1px solid var(--color-border);
            padding: 10px;
            text-align: center;
        }

        .sa-grid-pager table {
            margin: 0 auto;
            border-collapse: separate;
            border-spacing: 4px 0;
        }

        .sa-grid-pager a,
        .sa-grid-pager span {
            display: inline-block;
            min-width: 28px;
            padding: 4px 8px;
            border-radius: var(--radius-sm);
            font-size: 13px;
            font-weight: 600;
            text-decoration: none;
        }

        .sa-grid-pager a {
            color: var(--color-primary);
            border: 1px solid var(--color-border-dark);
        }

            .sa-grid-pager a:hover {
                background-color: var(--color-accent-light);
                border-color: var(--color-accent);
                color: var(--color-accent);
            }

        .sa-grid-pager span {
            background-color: var(--color-accent);
            color: #FFFFFF;
            border: 1px solid var(--color-accent);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card sa-card-large" style="max-width: 900px;">

            <h2 id="hTitulo" runat="server" class="sa-title"></h2>

            <!-- Mensajes de estado / alertas -->
            <asp:Label ID="lblMessage" runat="server" CssClass="sa-alert-success" Visible="false" />

            <!-- Avisos genéricos (BD eliminada / tabla de control alterada) -->
            <asp:Label ID="lblAvisoBD" runat="server" CssClass="sa-alert-error" Visible="false" />
            <asp:Label ID="lblAvisoControl" runat="server" CssClass="sa-alert-error" Visible="false" />

            <!-- Detalle de inconsistencias en tablas de negocio (una sola tabla) -->
            <asp:Panel ID="pnlDetalle" runat="server" Visible="false">
                <h3 id="hDetalle" runat="server" class="sa-section-title"></h3>
                <asp:Label ID="lblResumen" runat="server" CssClass="sa-summary" />

                <div class="sa-grid-wrapper">
                    <asp:GridView ID="gvInconsistencias" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="sa-grid"
                        GridLines="None"
                        BorderWidth="0"
                        CellPadding="0"
                        ShowHeaderWhenEmpty="false"
                        AllowPaging="true"
                        PageSize="25"
                        OnPageIndexChanging="gvInconsistencias_PageIndexChanging"
                        OnRowDataBound="gvInconsistencias_RowDataBound">
                        <PagerSettings Mode="NumericFirstLast" FirstPageText="«" LastPageText="»" PageButtonCount="7" />
                        <PagerStyle CssClass="sa-grid-pager" />
                        <Columns>
                            <asp:BoundField DataField="Tabla" />
                            <asp:BoundField DataField="Tipo" />
                            <asp:BoundField DataField="Detalle" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <!-- Recálculo de dígitos verificadores -->
            <asp:Panel ID="pnlRecalcular" runat="server">
                <div class="sa-form-group">
                    <asp:Label ID="lblIntegridad" runat="server" CssClass="sa-label"></asp:Label>
                    <asp:Button ID="btnRecalcular" runat="server" OnClick="btnRecalcular_Click" CssClass="sa-btn-primary" />
                </div>

                <hr style="border: 0; border-top: 1px solid var(--color-border); margin: 20px 0;" />
            </asp:Panel>

            <!-- Restauración de base de datos -->
            <div class="sa-form-group sa-file-group">
                <asp:Label ID="lblRestore" runat="server" CssClass="sa-label"></asp:Label>
                <asp:FileUpload ID="fileRestore" runat="server" CssClass="sa-file-input" />
            </div>

            <div class="sa-action-grid">
                <asp:Button ID="btnRestore" runat="server" OnClick="btnRestore_Click" CssClass="sa-btn-primary" />
                <asp:Button ID="btnSalir" runat="server" OnClick="btnSalir_Click" CssClass="sa-btn-secondary" CausesValidation="false" />
            </div>

        </div>
    </div>

    <script>
        window.addEventListener('pageshow', function (e) {
            var nav = performance.getEntriesByType('navigation')[0];
            if (e.persisted || (nav && nav.type === 'back_forward')) {
                window.location.replace(window.location.href);
            }
        });
    </script>

</asp:Content>