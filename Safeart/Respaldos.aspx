<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Respaldos.aspx.cs" Inherits="Safeart.Respaldos" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 500px;">
            
            <h2 runat="server" class="sa-title">Gestión de Respaldos</h2>

            <!-- Mensaje de Feedback -->
            <asp:Label ID="lblMessage" runat="server" Visible="false" />

            <!-- Sección de Backup -->
            <div style="background-color: var(--color-bg-app); border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 20px; margin-bottom: 20px;">
                <h3 runat="server" style="color: var(--color-primary); font-size: 16px; margin-top: 0; margin-bottom: 12px;">Crear Copia de Seguridad</h3>
                <p runat="server" style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 15px;">Genera un archivo de respaldo (.bak) del estado actual de la base de datos del sistema.</p>
                
                <asp:Button ID="btnAplicarB" runat="server" Text="Generar Backup" CssClass="sa-btn-primary" OnClick="btnAplicarB_Click" />
            </div>

            <!-- Sección de Restore -->
            <div style="background-color: var(--color-bg-app); border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 20px; margin-bottom: 20px;">
                <h3 runat="server" style="color: var(--color-primary); font-size: 16px; margin-top: 0; margin-bottom: 12px;">Restaurar Base de Datos</h3>
                <p runat="server" style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 15px;">Seleccione un archivo de respaldo con extensión <strong>.bak</strong> para restaurar el sistema.</p>
                
                <div class="sa-form-group">
                    <asp:FileUpload ID="fileRestore" runat="server" CssClass="sa-input" style="padding: 6px;" />
                </div>

                <asp:Button ID="btnAplicarR" runat="server" Text="Restaurar Base de Datos" CssClass="sa-btn-secondary" OnClick="btnAplicarR_Click" />
            </div>

            <!-- Botón Volver / Salir -->
            <div style="text-align: center; margin-top: 20px;">
                <asp:Button ID="btnSalir" runat="server" Text="← Volver al Menú" CssClass="sa-btn-secondary" style="background-color: #64748B;" OnClick="btnSalir_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>