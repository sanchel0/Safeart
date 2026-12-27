<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs" Inherits="Safeart.Perfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 520px;">
            
            <h2 runat="server" class="sa-title">MI PERFIL</h2>

            <!-- Mensajes de Error y Éxito -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false" Style="color:#DC2626; display:block; margin-bottom:15px; font-size:13px;"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false" Style="color:#16A34A; display:block; margin-bottom:15px; font-size:13px;"></asp:Label>

            <!-- ================= VISTA DE LECTURA ================= -->
            <asp:Panel ID="pnlLectura" runat="server">
                <div class="sa-form-group">
                    <asp:Label ID="lblNombreLabel" runat="server" Text="Nombre y Apellido:" CssClass="sa-label"></asp:Label>
                    <asp:Label ID="lblNombreVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblUsernameLabel" runat="server" Text="Nombre de Usuario:" CssClass="sa-label"></asp:Label>
                    <asp:Label ID="lblUsernameVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblEmailLabel" runat="server" Text="Correo Electrónico:" CssClass="sa-label"></asp:Label>
                    <asp:Label ID="lblEmailVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblPerfilLabel" runat="server" Text="Rol:" CssClass="sa-label"></asp:Label>
                    <asp:Label ID="lblPerfilVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                </div>

                <asp:Panel ID="pnlFiscalLectura" runat="server" Visible="false">
                    <div class="sa-form-group">
                        <asp:Label ID="lblCuitLabel" runat="server" Text="CUIT / CUIL:" CssClass="sa-label"></asp:Label>
                        <asp:Label ID="lblCuitVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                    </div>
                    <div class="sa-form-group">
                        <asp:Label ID="lblIvaLabel" runat="server" Text="Condición frente al IVA:" CssClass="sa-label"></asp:Label>
                        <asp:Label ID="lblIvaVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                    </div>
                    <div class="sa-form-group">
                        <asp:Label ID="lblRazonLabel" runat="server" Text="Razón Social:" CssClass="sa-label"></asp:Label>
                        <asp:Label ID="lblRazonVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                    </div>
                    <asp:Panel ID="pnlCbuLectura" runat="server" Visible="false">
                        <div class="sa-form-group">
                            <asp:Label ID="lblCbuLabel" runat="server" Text="CBU / Alias:" CssClass="sa-label"></asp:Label>
                            <asp:Label ID="lblCbuVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                        </div>
                    </asp:Panel>
                </asp:Panel>

                <%--<div class="sa-form-group">
                    <asp:Label ID="lblCuentaPagoLecturaLabel" runat="server" Text="Cuenta de Pago / Reembolso:" CssClass="sa-label"></asp:Label>
                    <asp:Label ID="lblCuentaPagoVal" runat="server" CssClass="sa-input-readonly"></asp:Label>
                </div>--%>

                <hr style="margin: 20px 0; border: 0; border-top: 1px solid #eee;" />

                <div class="sa-form-group">
                    <asp:Button ID="btnMostrarEdicion" runat="server" Text="Modificar Perfil" 
                        CssClass="sa-btn-secondary" OnClick="btnMostrarEdicion_Click" CausesValidation="false" />
                </div>

                <div class="sa-form-group">
                    <asp:Button ID="btnCambiarClave" runat="server" Text="Cambiar Contraseña" 
                        CssClass="sa-btn-primary" OnClick="btnCambiarClave_Click" CausesValidation="false" />
                </div>

                <div class="sa-form-group" style="margin-top: 15px;">
                    <asp:Button ID="btnEliminarCuenta" runat="server" Text="Desactivar Cuenta" 
                        CssClass="sa-btn-secondary" OnClick="btnEliminarCuenta_Click" CausesValidation="false"
                        Style="background-color: #FEE2E2; color: #DC2626; border: 1px solid #FCA5A5;"
                        OnClientClick="return confirm('¿Estás seguro de que deseas desactivar tu cuenta? Perderás el acceso al sistema de forma permanente y no podrás volver a iniciar sesión.');" />
                </div>
            </asp:Panel>


            <!-- ================= PANEL DE EDICIÓN DESPLEGABLE ================= -->
            <asp:Panel ID="pnlEdicion" runat="server" Visible="false">
                <h3 runat="server" style="font-size: 16px; margin-bottom: 15px; color: #18224B; font-weight: 600;">Editar Datos Personales</h3>

                <div class="sa-form-group">
                    <asp:Label ID="lblEditNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="sa-input" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                        ErrorMessage="El nombre es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revNombre" runat="server" ControlToValidate="txtNombre"
                        ValidationExpression="^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"
                        ErrorMessage="El nombre solo debe contener letras (sin números ni símbolos)." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblEditApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtApellido" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido"
                        ErrorMessage="El apellido es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revApellido" runat="server" ControlToValidate="txtApellido"
                        ValidationExpression="^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"
                        ErrorMessage="El apellido solo debe contener letras (sin números ni símbolos)." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblEditUsername" runat="server" Text="Nombre de Usuario" AssociatedControlID="txtUsername" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="sa-input" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                        ErrorMessage="El nombre de usuario es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblEditCorreo" runat="server" Text="Correo Electrónico" AssociatedControlID="txtCorreo" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="sa-input" MaxLength="254"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo"
                        ErrorMessage="El correo es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo"
                        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                        ErrorMessage="Formato de correo inválido." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                </div>

                <asp:Panel ID="pnlFiscalEdicion" runat="server" Visible="false">
                    <div style="margin-top: 25px; border-top: 1px solid #eee; padding-top: 15px;">
                        <h3 runat="server" style="font-size: 16px; margin-bottom: 12px; color: #18224B; font-weight: 600;">Datos Fiscales</h3>

                        <div class="sa-form-group">
                            <asp:Label ID="lblEditCuit" runat="server" Text="CUIT / CUIL" AssociatedControlID="txtCuit" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtCuit" runat="server" CssClass="sa-input" MaxLength="13"></asp:TextBox>
                            <asp:Label ID="lblCuitFijo" runat="server" Visible="false" Style="font-size:11px; color:#6b7280; font-style:italic; display:block;"
                                Text="El CUIT/CUIL no puede modificarse. Si es incorrecto, contactá a soporte."></asp:Label>
                            <asp:CustomValidator ID="cvCuit" runat="server" ControlToValidate="txtCuit" ValidateEmptyText="true"
                                OnServerValidate="cvCuit_ServerValidate" ErrorMessage="El CUIT/CUIL no es válido."
                                Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:CustomValidator>
                        </div>

                        <div class="sa-form-group">
                            <asp:Label ID="lblEditIva" runat="server" Text="Condición frente al IVA" AssociatedControlID="ddlCondicionIVA" CssClass="sa-label"></asp:Label>
                            <asp:DropDownList ID="ddlCondicionIVA" runat="server" CssClass="sa-input"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCondicionIVA" runat="server" ControlToValidate="ddlCondicionIVA" InitialValue=""
                                ErrorMessage="Debe seleccionar la condición frente al IVA." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                        </div>

                        <div class="sa-form-group">
                            <asp:Label ID="lblEditRazon" runat="server" Text="Razón Social / Nombre completo" AssociatedControlID="txtRazonSocial" CssClass="sa-label"></asp:Label>
                            <asp:TextBox ID="txtRazonSocial" runat="server" CssClass="sa-input" MaxLength="150"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvRazonSocial" runat="server" ControlToValidate="txtRazonSocial"
                                ErrorMessage="La razón social es obligatoria." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                        </div>

                        <asp:Panel ID="pnlCbuEdicion" runat="server" Visible="false">
                            <div class="sa-form-group">
                                <asp:Label ID="lblEditCbu" runat="server" Text="CBU / Alias (para recibir tus cobros)" AssociatedControlID="txtCbuAlias" CssClass="sa-label"></asp:Label>
                                <asp:TextBox ID="txtCbuAlias" runat="server" CssClass="sa-input" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCbuAlias" runat="server" ControlToValidate="txtCbuAlias"
                                    ErrorMessage="El CBU/Alias es obligatorio para artistas." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                                <asp:CustomValidator ID="cvCbuAlias" runat="server" ControlToValidate="txtCbuAlias"
                                    OnServerValidate="cvCbuAlias_ServerValidate"
                                    ErrorMessage="Ingresá un CBU (22 dígitos) o un alias válido (6 a 20 caracteres)."
                                    Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:CustomValidator>
                            </div>
                        </asp:Panel>

                    </div>
                </asp:Panel>

                <div class="sa-form-group" style="margin-top: 20px;">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="sa-btn-primary" OnClick="btnGuardar_Click" />
                </div>

                <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>
            </asp:Panel>

        </div>
    </div>

</asp:Content>