<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlIdioma.ascx.cs" Inherits="Safeart.CtrlIdioma" %>

<asp:DropDownList ID="ddlIdioma" runat="server" CssClass="sa-input" style="width: auto;"
    autocomplete="off" AutoPostBack="true" CausesValidation="false" OnSelectedIndexChanged="ddlIdioma_SelectedIndexChanged">
    <asp:ListItem Value="es" Text="Español" />
    <asp:ListItem Value="en" Text="English" />
</asp:DropDownList>
