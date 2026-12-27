<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="FormPlan.aspx.cs" Inherits="Safeart.FormPlan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 480px;">

            <!-- Título dinámico (Alta o Modificación) -->
            <h2 runat="server" class="sa-title"><asp:Literal ID="litTituloForm" runat="server" /></h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <div class="sa-form-group">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre del plan" AssociatedControlID="txtNombre" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                    ErrorMessage="El nombre es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblDescripcion" runat="server" Text="Descripción de beneficios (opcional)" AssociatedControlID="txtDescripcion" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblPrecio" runat="server" Text="Precio mensual" AssociatedControlID="txtPrecio" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtPrecio" runat="server" CssClass="sa-input"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPrecio" runat="server" ControlToValidate="txtPrecio"
                    ErrorMessage="El precio mensual es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Plan" CssClass="sa-btn-primary" OnClick="btnGuardar_Click" />
            </div>

            <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>
