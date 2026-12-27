<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CambiarClave.aspx.cs" Inherits="Safeart.CambiarClave" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 450px;">
            
            <h2 runat="server" class="sa-title">CAMBIAR CONTRASEÑA</h2>

            <!-- Feedback al usuario -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false" Style="color:#DC2626; display:block; margin-bottom:15px; font-size:13px;"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false" Style="color:#16A34A; display:block; margin-bottom:15px; font-size:13px;"></asp:Label>

            <!-- Contraseña Actual -->
            <div class="sa-form-group">
                <asp:Label ID="lblClaveActual" runat="server" Text="Contraseña Actual" AssociatedControlID="txtClaveActual" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtClaveActual" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvClaveActual" runat="server" ControlToValidate="txtClaveActual" 
                    ErrorMessage="La contraseña actual es obligatoria." ForeColor="#DC2626" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <!-- Nueva Contraseña -->
            <div class="sa-form-group">
                <asp:Label ID="lblNuevaClave" runat="server" Text="Nueva Contraseña" AssociatedControlID="txtNuevaClave" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtNuevaClave" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvNuevaClave" runat="server" ControlToValidate="txtNuevaClave" 
                    ErrorMessage="La nueva contraseña es obligatoria." ForeColor="#DC2626" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <!-- Confirmar Nueva Contraseña -->
            <div class="sa-form-group">
                <asp:Label ID="lblConfirmarNuevaClave" runat="server" Text="Confirmar Nueva Contraseña" AssociatedControlID="txtConfirmarNuevaClave" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtConfirmarNuevaClave" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvConfirmarNuevaClave" runat="server" ControlToValidate="txtConfirmarNuevaClave" 
                    ErrorMessage="Debe confirmar la nueva contraseña." ForeColor="#DC2626" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvNuevaClave" runat="server" ControlToValidate="txtConfirmarNuevaClave" ControlToCompare="txtNuevaClave"
                    ErrorMessage="Las contraseñas no coinciden entre sí." ForeColor="#DC2626" Display="Dynamic" Font-Size="12px"></asp:CompareValidator>
            </div>

            <!-- Guardar Cambios -->
            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnGuardarCambios" runat="server" Text="Guardar Cambios" CssClass="sa-btn-primary" OnClick="btnGuardarCambios_Click" />
            </div>

            <!-- Volver al Perfil -->
            <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                <asp:Button ID="btnVolver" runat="server" Text="Volver al Perfil" CssClass="sa-btn-secondary" OnClick="btnVolver_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>