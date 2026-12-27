<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ListadoPerfiles.aspx.cs" Inherits="Safeart.ListadoPerfiles" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .perfiles-contenedor { max-height: 60vh; overflow-y: auto; padding: 12px; border: 1px solid var(--color-border-dark); border-radius: var(--radius-sm); }
        .perfiles-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; align-items: start; }
        .perfil-card { border: 1px solid var(--color-border-dark); border-radius: var(--radius-sm); background: white; padding: 15px; display: flex; flex-direction: column; gap: 10px; height: 290px; box-sizing: border-box; }
        .perfil-header { display: flex; justify-content: space-between; align-items: flex-start; gap: 10px; }
        .perfil-nombre { font-weight: bold; font-size: 16px; overflow-wrap: anywhere; }
        .perfil-detalle { font-size: 12px; color: #666; }
        .perfil-estado { font-size: 11px; padding: 3px 8px; border-radius: 10px; white-space: nowrap; }
        .estado-activo { background: #e3f4e6; color: #1e6b30; }
        .estado-inactivo { background: #eeeeee; color: #666666; }
        .perfil-arbol { flex: 1; min-height: 0; overflow: auto; border-top: 1px solid #ddd; border-bottom: 1px solid #ddd; padding: 8px 0; }
        .perfil-acciones { display: flex; justify-content: flex-end; gap: 8px; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 runat="server" class="sa-title">Gestión de Perfiles y Permisos</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Barra de Filtros y Botones de Creación -->
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; flex-wrap: wrap; gap: 15px;">

                <div style="display: flex; align-items: center; gap: 10px;">
                    <asp:Label ID="lblFiltro" runat="server" Text="Filtrar por:" CssClass="sa-label" style="margin-bottom: 0;"></asp:Label>
                    <asp:DropDownList ID="ddlFiltro" runat="server" CssClass="sa-input" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltro_SelectedIndexChanged" style="width: 180px;">
                        <asp:ListItem Text="Todos" Value="Todos" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Solo Roles" Value="Rol"></asp:ListItem>
                        <asp:ListItem Text="Solo Familias" Value="Familia"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div style="display: flex; gap: 10px;">
                    <asp:Button ID="btnNuevoRol" runat="server" Text="+ Nuevo Rol" CssClass="sa-btn-primary" style="width: auto; padding: 10px 15px;" OnClick="btnNuevoRol_Click" />
                    <asp:Button ID="btnNuevaFamilia" runat="server" Text="+ Nueva Familia" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 15px;" OnClick="btnNuevaFamilia_Click" />
                </div>

            </div>

            <asp:Label ID="lblVacio" runat="server" Visible="false"></asp:Label>

            <!-- Tarjetas de perfiles -->
            <div id="contenedorPerfiles" class="perfiles-contenedor">
            <div class="perfiles-grid">
                <asp:Repeater ID="rptPerfiles" runat="server" OnItemDataBound="rptPerfiles_ItemDataBound" OnItemCommand="rptPerfiles_ItemCommand">
                    <ItemTemplate>
                        <div class="perfil-card">
                            <div class="perfil-header">
                                <div>
                                    <div class="perfil-nombre"><%#: Traducir((string)Eval("Nombre")) %></div>
                                    <div class="perfil-detalle"><%#: Traducir((string)Eval("Tipo")) %> · #<%#: Eval("Codigo") %></div>
                                </div>
                                <span class='<%# (bool)Eval("Activo") ? "perfil-estado estado-activo" : "perfil-estado estado-inactivo" %>'>
                                    <%#: Traducir((bool)Eval("Activo") ? "Activo" : "Inactivo") %>
                                </span>
                            </div>

                            <div class="perfil-arbol">
                                <asp:TreeView ID="tvwHijos" runat="server" ShowLines="true"></asp:TreeView>
                                <asp:Label ID="lblSinHijos" runat="server" CssClass="perfil-detalle" Visible="false"></asp:Label>
                            </div>

                            <div class="perfil-acciones">
                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="ModificarPerfil"
                                    CommandArgument='<%# Eval("Codigo") + "|" + Eval("TipoClave") %>'
                                    CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                <asp:Button ID="btnEstado" runat="server"
    Text='<%# Traducir((bool)Eval("Activo") ? "Desactivar" : "Activar") %>'
    CommandName='<%# (bool)Eval("Activo") ? "DesactivarPerfil" : "ActivarPerfil" %>'
    CommandArgument='<%# Eval("Codigo") + "|" + Eval("TipoClave") %>'
    CssClass='<%# (bool)Eval("Activo") ? "sa-btn-danger" : "sa-btn-success" %>'
    style="padding: 6px 14px; font-size: 12px; width: auto;"
    OnClientClick='<%# (bool)Eval("Activo") ? ScriptConfirmarDesactivar : "" %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            </div>

            <!-- Conserva la posición del scroll al Activar/Desactivar -->
            <asp:HiddenField ID="hfScroll" runat="server" />
            <script>
                (function () {
                    var caja = document.getElementById('contenedorPerfiles');
                    var campo = document.getElementById('<%= hfScroll.ClientID %>');
                    caja.scrollTop = parseInt(campo.value, 10) || 0;
                    caja.addEventListener('scroll', function () { campo.value = Math.round(caja.scrollTop); });
                })();
            </script>

            <sa:CtrlConfirmar ID="ctrlConfirmar" runat="server" />
        </div>
    </div>

</asp:Content>



<%--<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ListadoPerfiles.aspx.cs" Inherits="Safeart.ListadoPerfiles" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">
            
            <h2 runat="server" class="sa-title">Gestión de Perfiles y Permisos</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Barra de Filtros y Botones de Creación -->
            <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; flex-wrap: wrap; gap: 15px;">
                
                <div style="display: flex; align-items: center; gap: 10px;">
                    <asp:Label ID="lblFiltro" runat="server" Text="Filtrar por:" CssClass="sa-label" style="margin-bottom: 0;"></asp:Label>
                    <asp:DropDownList ID="ddlFiltro" runat="server" CssClass="sa-input" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltro_SelectedIndexChanged" style="width: 180px;">
                        <asp:ListItem Text="Todos" Value="Todos" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Solo Roles" Value="Rol"></asp:ListItem>
                        <asp:ListItem Text="Solo Familias" Value="Familia"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div style="display: flex; gap: 10px;">
                    <asp:Button ID="btnNuevoRol" runat="server" Text="+ Nuevo Rol" CssClass="sa-btn-primary" style="width: auto; padding: 10px 15px;" OnClick="btnNuevoRol_Click" />
                    <asp:Button ID="btnNuevaFamilia" runat="server" Text="+ Nueva Familia" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 15px;" OnClick="btnNuevaFamilia_Click" />
                </div>

            </div>

            <!-- Grilla Unificada -->
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvPerfiles" runat="server" AutoGenerateColumns="False" 
                    OnRowCreated="gvPerfiles_RowCreated" DataKeyNames="Codigo,Tipo" OnRowCommand="gvPerfiles_RowCommand" CssClass="sa-input" style="width: 100%; border-collapse: collapse;">
                    <Columns>
                        <asp:BoundField DataField="Codigo" HeaderText="Código" ReadOnly="True" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre del Perfil" />
                        <asp:BoundField DataField="Tipo" HeaderText="Tipo" />
                        <asp:CheckBoxField DataField="Activo" HeaderText="Activo" ReadOnly="True" />
                        
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="ModificarPerfil" CommandArgument='<%# Eval("Codigo") + "|" + Eval("Tipo") %>' CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                <asp:Button ID="btnEstado" runat="server"
                                    Text='<%# (bool)Eval("Activo") ? "Desactivar" : "Activar" %>'
                                    CommandName='<%# (bool)Eval("Activo") ? "DesactivarPerfil" : "ActivarPerfil" %>'
                                    CommandArgument='<%# Eval("Codigo") + "|" + Eval("Tipo") %>'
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

</asp:Content>--%>