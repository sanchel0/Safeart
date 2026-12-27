<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoUsuarios.aspx.cs" Inherits="Safeart.ListadoUsuarios" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Gestión de Usuarios</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <div style="display: flex; flex-wrap: wrap; gap: 15px; align-items: flex-end; margin-bottom: 20px;">
                <div>
                    <label runat="server" for="<%= ddlFiltroActivo.ClientID %>" style="display:block; font-size:12px; margin-bottom:4px;">Estado</label>
                    <asp:DropDownList ID="ddlFiltroActivo" runat="server" CssClass="sa-input" style="width: auto; min-width: 140px;">
                        <asp:ListItem Value="" Text="Todos" />
                        <asp:ListItem Value="1" Text="Activos" />
                        <asp:ListItem Value="0" Text="Inactivos" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label runat="server" for="<%= ddlFiltroBloqueo.ClientID %>" style="display:block; font-size:12px; margin-bottom:4px;">Bloqueo</label>
                    <asp:DropDownList ID="ddlFiltroBloqueo" runat="server" CssClass="sa-input" style="width: auto; min-width: 140px;">
                        <asp:ListItem Value="" Text="Todos" />
                        <asp:ListItem Value="1" Text="Bloqueados" />
                        <asp:ListItem Value="0" Text="No bloqueados" />
                    </asp:DropDownList>
                </div>

                <div>
                    <label runat="server" for="<%= ddlFiltroRol.ClientID %>" style="display:block; font-size:12px; margin-bottom:4px;">Rol</label>
                    <asp:DropDownList ID="ddlFiltroRol" runat="server" CssClass="sa-input" style="width: auto; min-width: 160px;">
                    </asp:DropDownList>
                </div>

                <div>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px; margin-left: 5px;" OnClick="btnLimpiar_Click" />
                </div>
            </div>

            <div style="margin-bottom: 20px; text-align: right;">
                <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo Usuario" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnNuevo_Click" />
            </div>

            <div style="overflow-x: auto;">
                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="ID" OnRowCommand="gvUsuarios_RowCommand" OnRowCreated="gvUsuarios_RowCreated" OnRowDataBound="gvUsuarios_RowDataBound" CssClass="sa-input" style="width: 100%; border-collapse: collapse;"
                    EmptyDataText="No hay usuarios registrados o no cumplen con los filtros de búsqueda.">
                    <Columns>
                        <asp:BoundField DataField="Username" HeaderText="Usuario" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Apellido" HeaderText="Apellido" />
                        <asp:BoundField DataField="Correo" HeaderText="Correo" />
                        <asp:BoundField DataField="NombreRol" HeaderText="Rol" />
                        <asp:CheckBoxField DataField="Activo" HeaderText="Activo" ReadOnly="true" />
                        <asp:CheckBoxField DataField="Bloqueo" HeaderText="Bloqueado" ReadOnly="true" />

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="Modificar" CommandArgument='<%# Eval("ID") %>' CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                <asp:Button ID="btnEstado" runat="server"
                                    Text='<%# (bool)Eval("Activo") ? "Desactivar" : "Activar" %>'
                                    CommandName='<%# (bool)Eval("Activo") ? "Desactivar" : "Activar" %>'
                                    CommandArgument='<%# Eval("ID") %>'
                                    CssClass='<%# (bool)Eval("Activo") ? "sa-btn-danger" : "sa-btn-success" %>'
                                    style="padding: 6px 14px; font-size: 12px; width: auto; margin-left: 5px;"
                                    OnClientClick='<%# (bool)Eval("Activo") ? ScriptConfirmarDesactivar : "" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <sa:CtrlConfirmar ID="ctrlConfirmar" runat="server" />

        </div>
    </div>

</asp:Content>