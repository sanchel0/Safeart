<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Safeart.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Si la página requiere un meta o script específico, va aquí -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card">
            
            <h2 runat="server" class="sa-title">INGRESAR AL SITIO</h2>

            <!-- Mensaje de error general del sistema -->
            <asp:Label ID="lblMensaje" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <!-- Control B: Nombre de usuario -->
            <div class="sa-form-group">
                <asp:Label ID="lblUsuario" runat="server" Text="Ingrese su usuario" AssociatedControlID="txtUsername" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="sa-input" Placeholder="Usuario"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsername" 
                    ErrorMessage="El usuario es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Control C: Contraseña -->
            <div class="sa-form-group">
                <asp:Label ID="lblContrasenia" runat="server" Text="Ingrese su contraseña" AssociatedControlID="txtPassword" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="Contraseña"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvContrasenia" runat="server" ControlToValidate="txtPassword" 
                    ErrorMessage="La contraseña es obligatoria." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Control D: Botón de Login -->
            <div class="sa-form-group">
                <asp:Button ID="btnLogin" runat="server" Text="Iniciar Sesión" CssClass="sa-btn-primary" OnClick="btnLogin_Click" />
            </div>

            <div class="sa-form-group" style="text-align: center; margin-top: 15px;">
                <asp:LinkButton ID="lnkOlvidasteClave" runat="server" PostBackUrl="~/RestablecerPassword.aspx"
        CausesValidation="false" Style="color: #6a1b9a; text-decoration: none; font-size: 0.9em; font-weight: 500;" OnClick="lnkOlvidasteClave_Click">¿Olvidaste tu contraseña?</asp:LinkButton>
            </div>

        </div>
    </div>

</asp:Content>