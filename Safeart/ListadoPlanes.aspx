<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoPlanes.aspx.cs" Inherits="Safeart.ListadoPlanes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Planes de Suscripción</h2>

            <!-- Mensajes de feedback -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Filtro por estado -->
            <div style="display: flex; gap: 15px; flex-wrap: wrap; align-items: flex-end; margin-bottom: 20px;">
                <div style="width: 200px;">
                    <asp:Label ID="lblEstado" runat="server" Text="Estado" AssociatedControlID="ddlEstado" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="sa-input"></asp:DropDownList>
                </div>
                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" CausesValidation="false" />
                </div>

                <div>
                    <asp:Button ID="btnVolver" runat="server" Text="Volver" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnVolver_Click" CausesValidation="false" />
                </div>
            </div>

            <!-- Grilla de Planes (Sin botón de Nuevo Plan, porque son fijos) -->
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvPlanes" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="PlanSuscripcionId" OnRowCommand="gvPlanes_RowCommand"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse;"
                    EmptyDataText="No existen planes registrados.">
                    <Columns>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre del Plan" ReadOnly="true" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Beneficios / Características" ReadOnly="true" />
                        <asp:BoundField DataField="PrecioMensual" HeaderText="Precio Mensual" DataFormatString="{0:C2}" ReadOnly="true" />
                        <asp:TemplateField HeaderText="Estado">
    <ItemTemplate>
        <%# Traducir((bool)Eval("Activo") ? "Activo" : "Inactivo") %>
    </ItemTemplate>
</asp:TemplateField>

                        <asp:TemplateField HeaderText="Acciones">
    <ItemTemplate>
        <div style="display: flex; gap: 6px;">
            <asp:Button ID="btnEditar" runat="server"
                Text='<%# Traducir("Modificar Precio/Estado") %>'
                CommandName="Modificar"
                CommandArgument='<%# Eval("PlanSuscripcionId") %>'
                CssClass="sa-btn-secondary"
                style="padding: 6px 14px; font-size: 12px; width: auto;"
                CausesValidation="false" />
            <asp:Button ID="btnCambiarEstado" runat="server"
                Text='<%# Traducir((bool)Eval("Activo") ? "Desactivar" : "Activar") %>'
                CommandName='<%# (bool)Eval("Activo") ? "Desactivar" : "Activar" %>'
                CommandArgument='<%# Eval("PlanSuscripcionId") %>'
                CssClass='<%# (bool)Eval("Activo") ? "sa-btn-primary" : "sa-btn-secondary" %>'
                style="padding: 6px 14px; font-size: 12px; width: auto;"
                OnClientClick='<%# (bool)Eval("Activo") ? ScriptConfirmarDesactivar : "" %>'
                CausesValidation="false" />
        </div>
    </ItemTemplate>
</asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <!-- Panel / Formulario Inline para Modificar Precio y Estado (Se abre al hacer clic en Modificar) -->
            <asp:Panel ID="pnlEditarPlan" runat="server" Visible="false" style="margin-top: 30px; padding: 20px; border: 1px solid #E5E7EB; border-radius: 8px; background: #F9FAFB;">
                <h3 style="margin-top: 0; font-size: 18px; color: #111827;"><asp:Literal ID="litTituloEdicionPlan" runat="server" /></h3>
    
                <asp:HiddenField ID="hfPlanIdEdicion" runat="server" />

                <div class="sa-form-group" style="margin-top: 15px;">
                    <asp:Label ID="lblPrecioEdicion" runat="server" Text="Nuevo Precio Mensual ($)" AssociatedControlID="txtPrecioEdicion" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtPrecioEdicion" runat="server" CssClass="sa-input" style="max-width: 250px;"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPrecio" runat="server" ControlToValidate="txtPrecioEdicion" ValidationGroup="ValEdicionPlan"
                        ErrorMessage="El precio es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                </div>

                <div style="display: flex; gap: 10px; margin-top: 20px;">
                    <asp:Button ID="btnGuardarEdicion" runat="server" Text="Guardar Precio" CssClass="sa-btn-primary" ValidationGroup="ValEdicionPlan" OnClick="btnGuardarEdicion_Click" style="width: auto; padding: 8px 16px;" />
                    <asp:Button ID="btnCancelarEdicion" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelarEdicion_Click" CausesValidation="false" style="width: auto; padding: 8px 16px;" />
                </div>
            </asp:Panel>

        </div>
    </div>

</asp:Content>