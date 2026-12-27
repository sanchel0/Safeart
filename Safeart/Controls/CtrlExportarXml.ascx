<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlExportarXml.ascx.cs" Inherits="Safeart.CtrlExportarXml" %>
<asp:Button ID="btnExportar" runat="server" Text="Exportar XML" CssClass="sa-btn-secondary"
    style="width: auto; padding: 10px 20px;" OnClick="btnExportar_Click" CausesValidation="false" />
<asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>