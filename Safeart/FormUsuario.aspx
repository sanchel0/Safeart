<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="FormUsuario.aspx.cs" Inherits="Safeart.FormUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 480px;">

            <h2 runat="server" class="sa-title"><asp:Literal ID="litTituloForm" runat="server" /></h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <div class="sa-form-group">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="sa-input" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                    ErrorMessage="El nombre es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtApellido" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido"
                    ErrorMessage="El apellido es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblCorreo" runat="server" Text="Correo Electrónico" AssociatedControlID="txtCorreo" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="sa-input" MaxLength="254"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvCorreo" runat="server" ControlToValidate="txtCorreo"
                    ErrorMessage="El correo es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txtCorreo"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="Formato de correo inválido." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Nombre de Usuario" AssociatedControlID="txtUsername" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="sa-input" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                    ErrorMessage="El nombre de usuario es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <!-- Solo visible en el alta -->
            <asp:Panel ID="pnlPassword" runat="server" CssClass="sa-form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Contraseña inicial" AssociatedControlID="txtPassword" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="sa-input"></asp:TextBox>
            </asp:Panel>

            <div class="sa-form-group">
                <asp:Label ID="lblRol" runat="server" Text="Rol del Sistema" AssociatedControlID="ddlRol" CssClass="sa-label"></asp:Label>
                <asp:DropDownList ID="ddlRol" runat="server" CssClass="sa-input"
                    AutoPostBack="true" CausesValidation="false"
                    OnSelectedIndexChanged="ddlRol_SelectedIndexChanged"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvRol" runat="server" ControlToValidate="ddlRol" InitialValue=""
                    ErrorMessage="Debe seleccionar un rol." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <!-- Estructura del rol seleccionado (solo lectura) -->
            <asp:Panel ID="pnlEstructura" runat="server" Visible="false" CssClass="sa-form-group">
                <asp:Label ID="lblEstructura" runat="server" Text="Composición del rol (solo lectura)" CssClass="sa-label"></asp:Label>
                <div style="border: 1px solid #E5E7EB; border-radius: 8px; padding: 10px; max-height: 300px; overflow: auto; background: #F9FAFB;">
                    <asp:TreeView ID="tvPermisos" runat="server" ShowLines="true" ExpandDepth="FullyExpand"
                        ShowCheckBoxes="None" Font-Size="13px">
                        <NodeStyle ForeColor="#111827" HorizontalPadding="3" />
                        <RootNodeStyle Font-Bold="true" />
                        <ParentNodeStyle Font-Bold="false" ForeColor="#1D4ED8" />
                        <LeafNodeStyle ForeColor="#374151" />
                    </asp:TreeView>
                </div>
            </asp:Panel>

            <div class="sa-form-group" style="display: flex; gap: 20px; align-items: center; margin-top: 15px;">
                <asp:CheckBox ID="chkBloqueo" runat="server" Text=" Bloqueado" />
                <asp:CheckBox ID="chkActivo" runat="server" Text=" Activo" Checked="true" />
            </div>

            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="sa-btn-primary" OnClick="btnGuardar_Click" />
            </div>

            <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>