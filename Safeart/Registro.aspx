<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="Safeart.Registro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 480px;">

            <h2 runat="server" class="sa-title">REGISTRO DE USUARIO</h2>

            <!-- Mensaje de error general -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false" Style="color:#DC2626; display:block; margin-bottom:15px; font-size:13px;"></asp:Label>

            <!-- Nombre -->
            <div class="sa-form-group">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="sa-input" MaxLength="50" Placeholder="Ej: Juan"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                    ErrorMessage="El nombre es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Apellido -->
            <div class="sa-form-group">
                <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtApellido" runat="server" CssClass="sa-input" MaxLength="100" Placeholder="Ej: Pérez"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido"
                    ErrorMessage="El apellido es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Correo Electrónico -->
            <div class="sa-form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Correo Electrónico" AssociatedControlID="txtEmail" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="sa-input" Placeholder="correo@ejemplo.com"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="El correo es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="Formato de correo inválido." ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
            </div>

            <!-- Perfil (se llena desde el code-behind) -->
            <div class="sa-form-group">
                <asp:Label ID="lblPerfil" runat="server" Text="Tipo de Perfil" AssociatedControlID="ddlPerfil" CssClass="sa-label"></asp:Label>
                <asp:DropDownList ID="ddlPerfil" runat="server" CssClass="sa-input"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvPerfil" runat="server" ControlToValidate="ddlPerfil" InitialValue=""
                    ErrorMessage="Debe seleccionar un perfil." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Username -->
            <div class="sa-form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Nombre de Usuario" AssociatedControlID="txtUsername" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="sa-input" MaxLength="50" Placeholder="Ej: usuario123"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                    ErrorMessage="El nombre de usuario es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Contraseña -->
            <div class="sa-form-group">
                <asp:Label ID="lblContrasenia" runat="server" Text="Contraseña" AssociatedControlID="txtContrasenia" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtContrasenia" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvContrasenia" runat="server" ControlToValidate="txtContrasenia"
                    ErrorMessage="La contraseña es obligatoria." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <!-- Confirmar Contraseña -->
            <div class="sa-form-group">
                <asp:Label ID="lblConfirmarContrasenia" runat="server" Text="Confirmar Contraseña" AssociatedControlID="txtConfirmarContrasenia" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtConfirmarContrasenia" runat="server" TextMode="Password" CssClass="sa-input" Placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvConfirmarContrasenia" runat="server" ControlToValidate="txtConfirmarContrasenia"
                    ErrorMessage="Debe reingresar la contraseña." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvContrasenia" runat="server" ControlToValidate="txtConfirmarContrasenia" ControlToCompare="txtContrasenia"
                    ErrorMessage="Las contraseñas no coinciden." ForeColor="Red" Display="Dynamic"></asp:CompareValidator>
            </div>

            <!-- ================= DATOS FISCALES ================= -->
            <div style="margin-top: 20px; border-top: 1px solid #eee; padding-top: 15px;">
                <h3 runat="server" style="font-size: 15px; margin-bottom: 12px; color: #18224B; font-weight: 600;">Datos Fiscales</h3>

                <div class="sa-form-group">
                    <asp:Label ID="lblCuit" runat="server" Text="CUIT / CUIL" AssociatedControlID="txtCuit" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtCuit" runat="server" CssClass="sa-input" MaxLength="13" Placeholder="Ej: 20-12345678-9"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCuit" runat="server" ControlToValidate="txtCuit"
                        ErrorMessage="El CUIT/CUIL es obligatorio." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="cvCuit" runat="server" ControlToValidate="txtCuit"
                        OnServerValidate="cvCuit_ServerValidate"
                        ErrorMessage="El CUIT/CUIL no es válido" ForeColor="Red" Display="Dynamic"></asp:CustomValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblCondicionIVA" runat="server" Text="Condición frente al IVA" AssociatedControlID="ddlCondicionIVA" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlCondicionIVA" runat="server" CssClass="sa-input"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvCondicionIVA" runat="server" ControlToValidate="ddlCondicionIVA" InitialValue=""
                        ErrorMessage="Debe seleccionar la condición frente al IVA" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblRazonSocial" runat="server" Text="Razón Social / Nombre completo" AssociatedControlID="txtRazonSocial" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="sa-input" MaxLength="150"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvRazonSocial" runat="server" ControlToValidate="txtRazonSocial"
                        ErrorMessage="La razón social es obligatoria." ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="sa-form-group" id="divCbuAlias" style="display:none;">
                    <asp:Label ID="lblCbuAlias" runat="server" Text="CBU / CVU / Alias (para recibir tus cobros)" AssociatedControlID="txtCbuAlias" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtCbuAlias" runat="server" CssClass="sa-input" MaxLength="50" Placeholder="Ej: mi.alias.mp o 22 dígitos"></asp:TextBox>
                    <asp:CustomValidator ID="cvCbuAlias" runat="server" ControlToValidate="txtCbuAlias"
                        ValidateEmptyText="true" OnServerValidate="cvCbuAlias_ServerValidate"
                        ClientValidationFunction="validarCbuAliasCliente"
                        ErrorMessage="Ingresá un CBU/CVU (22 dígitos) o un alias válido (6 a 20 caracteres)."
                        ForeColor="Red" Display="Dynamic"></asp:CustomValidator>
                </div>

                <script type="text/javascript">
                    function esArtistaSeleccionado() {
                        var ddl = document.getElementById('<%= ddlPerfil.ClientID %>');
                        return ddl && ddl.value === 'Artista';
                    }

                    function alternarCbuAlias() {
                        document.getElementById('divCbuAlias').style.display =
                            esArtistaSeleccionado() ? 'block' : 'none';
                    }

                    function validarCbuAliasCliente(source, args) {
                        if (!esArtistaSeleccionado()) { args.IsValid = true; return; }
                        var v = (args.Value || '').trim();
                        args.IsValid = /^\d{22}$/.test(v) || /^[a-zA-Z0-9.\-]{6,20}$/.test(v);
                    }

                    window.addEventListener('load', function () {
                        var ddl = document.getElementById('<%= ddlPerfil.ClientID %>');
                        ddl.addEventListener('change', alternarCbuAlias);
                        alternarCbuAlias();   // también al volver de un postback con error
                    });
                </script>

                <small runat="server" style="color: #6b7280; font-size: 11px; display: block; margin-bottom: 15px; font-style: italic;">* Se usan para emitir tus facturas. El CUIT/CUIL no podrá modificarse después.</small>
            </div>

            <!-- Botón Aceptar -->
            <div class="sa-form-group" style="margin-top: 20px;">
                <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" CssClass="sa-btn-primary" OnClick="btnAceptar_Click" />
            </div>

        </div>
    </div>

</asp:Content>