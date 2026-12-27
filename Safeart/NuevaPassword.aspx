<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="NuevaPassword.aspx.cs" Inherits="Safeart.NuevaPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 450px;">
            
            <h2 runat="server" class="sa-title">NUEVA CONTRASEÑA</h2>

            <p runat="server" style="text-align: center; font-size: 0.9em; margin-bottom: 20px; color: #555;">Ingrese su nueva contraseña para completar el proceso de recuperación.</p>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Panel del formulario (se oculta si el token es inválido) -->
            <asp:Panel ID="pnlFormulario" runat="server">
                
                <div class="sa-form-group">
                    <asp:Label ID="lblPassword" runat="server" Text="Nueva Contraseña" AssociatedControlID="txtPassword" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="sa-input"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" 
                        ErrorMessage="La contraseña es obligatoria" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="sa-form-group" style="margin-top: 25px;">
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar Contraseña" CssClass="sa-btn-primary" OnClick="btnActualizar_Click" />
                </div>

            </asp:Panel>

            <!-- Enlace Volver a Login -->
            <div class="sa-form-group" style="text-align: center; margin-top: 15px;">
                <asp:Button ID="btnVolver" runat="server" Text="Ir al Login" CssClass="sa-btn-secondary" OnClick="btnVolver_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>