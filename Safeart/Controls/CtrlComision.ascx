<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlComision.ascx.cs" Inherits="Safeart.CtrlComision" %>

<div class="sa-card" style="max-width: none;">
    <h3 style="color: var(--color-primary); margin-top: 0;"><%= Traducir("Comisión Global Vigente") %></h3>
    <p style="color: var(--color-text-muted);"><%= Traducir("Porcentaje actual retenido por la plataforma en transacciones exitosas.") %></p>

    <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
    <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

    <div style="font-size: 28px; font-weight: 800; color: var(--color-accent); margin: 15px 0;">
        <asp:Literal ID="litComisionActual" runat="server" Text="--" /> %
    </div>

    <hr style="border: 0; border-top: 1px solid var(--color-border); margin: 15px 0;" />

    <div style="display: flex; gap: 10px; align-items: center;">
        <asp:TextBox ID="txtNuevoPorcentaje" runat="server" placeholder="Nuevo %" CssClass="sa-input" style="width: 120px;" />
        <asp:Button ID="btnActualizarComision" runat="server" Text="Guardar" CssClass="sa-btn-primary"
            style="width: auto;" OnClick="btnActualizarComision_Click" />
    </div>
</div>
