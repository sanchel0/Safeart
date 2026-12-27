<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="FormPerfil.aspx.cs" Inherits="Safeart.FormPerfil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 30px;">
        <div class="sa-card sa-card-large" style="max-width: 900px;">
            
            <h2 runat="server" class="sa-title"><asp:Literal ID="litTitulo" runat="server" /></h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Nombre del Perfil -->
            <div class="sa-form-group">
                <asp:Label ID="lblNombre" runat="server" Text="Nombre del Rol / Familia" AssociatedControlID="txtNombrePerfil" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtNombrePerfil" runat="server" CssClass="sa-input"></asp:TextBox>
            </div>
            <div class="sa-form-group">
                <asp:CheckBox ID="chkActivo" runat="server" Text="Activo" Checked="true" />
            </div>

            <!-- Layout de 3 columnas: Disponibles | Botones | Asignados -->
            <div style="display: grid; grid-template-columns: 1fr auto 1fr; gap: 20px; margin-top: 20px; align-items: stretch;">
                
                <!-- Columna Izquierda: Listas disponibles -->
                <div style="display: flex; flex-direction: column; gap: 15px;">
                    <div>
                        <label runat="server" class="sa-label">Patentes Disponibles:</label>
                        <asp:ListBox ID="lstPatentes" runat="server" AutoPostBack="true" OnSelectedIndexChanged="lstPatentes_SelectedIndexChanged" CssClass="sa-input" Height="150px" SelectionMode="Single"></asp:ListBox>
                    </div>
                    <div>
                        <label runat="server" class="sa-label">Familias Disponibles:</label>
                        <asp:ListBox ID="lstFamilias" runat="server" AutoPostBack="true" OnSelectedIndexChanged="lstFamilias_SelectedIndexChanged" CssClass="sa-input" Height="150px" SelectionMode="Single"></asp:ListBox>
                    </div>
                </div>

                <!-- Columna Central: Botones de Asignación -->
                <div style="display: flex; flex-direction: column; justify-content: center; gap: 15px;">
                    <asp:Button ID="btnAsignar" runat="server" Text="&gt;&gt;" CssClass="sa-btn-primary" style="padding: 10px 15px;" OnClick="btnAsignar_Click" />
                    <asp:Button ID="btnQuitar" runat="server" Text="&lt;&lt;" CssClass="sa-btn-secondary" style="padding: 10px 15px;" OnClick="btnQuitar_Click" />
                </div>

                <!-- Columna Derecha: Árbol de Permisos Asignados -->
                <div>
                    <label runat="server" class="sa-label">Permisos Asignados (Árbol):</label>
                    <asp:TreeView ID="tvwPermisos" runat="server" CssClass="sa-input" style="height: 320px; overflow-y: auto; background-color: white; border: 1px solid var(--color-border-dark); border-radius: var(--radius-sm); padding: 10px;">
                    </asp:TreeView>
                </div>

            </div>

            <!-- Botonera Inferior -->
            <div style="display: flex; gap: 15px; margin-top: 30px; justify-content: flex-end;">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" style="width: 150px;" OnClick="btnCancelar_Click" CausesValidation="false" />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="sa-btn-primary" style="width: 180px;" OnClick="btnGuardar_Click" />
            </div>

        </div>
    </div>

</asp:Content>