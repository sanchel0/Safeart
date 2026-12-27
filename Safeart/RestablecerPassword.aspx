<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="RestablecerPassword.aspx.cs" Inherits="Safeart.RestablecerPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 450px;">
            
            <h2 runat="server" class="sa-title">RECUPERAR CONTRASEÑA</h2>

            <p runat="server" style="text-align: center; font-size: 0.9em; margin-bottom: 20px; color: #555;">Ingrese el correo electrónico asociado a su cuenta. Le enviaremos las instrucciones necesarias para restablecer su clave.</p>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- CONTROL B: Campo de Correo Electrónico -->
            <div class="sa-form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Correo Electrónico" AssociatedControlID="txtEmail" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="sa-input" Placeholder="correo@ejemplo.com"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" 
                    ErrorMessage="El correo electrónico es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="Formato de correo inválido." ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
            </div>

            <!-- CONTROL C: Botón Enviar enlace de recuperación -->
            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnEnviar" runat="server" Text="Enviar enlace de recuperación" CssClass="sa-btn-primary" OnClick="btnEnviar_Click" />
            </div>

            <!-- Enlace Volver a Login -->
            <div class="sa-form-group" style="text-align: center;">
                <asp:Button ID="btnVolver" runat="server" Text="Volver al Login" CssClass="sa-btn-secondary" OnClick="btnVolver_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>
