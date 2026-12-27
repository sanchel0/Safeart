<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="ListadoPlanes5.aspx.cs" Inherits="Safeart.ListadoPlanes5" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 1000px;">

            <h2 class="sa-title">Planes de Suscripción</h2>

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
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnFiltrar_Click" />
                </div>
            </div>

            <!-- Botón para Crear Plan -->
            <div style="margin-bottom: 20px; text-align: right;">
                <asp:Button ID="btnNuevo" runat="server" Text="+ Crear Plan" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnNuevo_Click" />
            </div>

            <!-- Grilla -->
            <div style="overflow-x: auto;">
                <asp:GridView ID="gvPlanes" runat="server" AutoGenerateColumns="False"
                    DataKeyNames="PlanSuscripcionId" OnRowCommand="gvPlanes_RowCommand"
                    CssClass="sa-input" style="width: 100%; border-collapse: collapse;"
                    EmptyDataText="No existen planes que coincidan con el criterio seleccionado.">
                    <Columns>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Beneficios" />
                        <asp:BoundField DataField="PrecioMensual" HeaderText="Precio Mensual" DataFormatString="{0:C2}" />
                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <%# (bool)Eval("Activo") ? "Activo" : "Inactivo" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <div style="display: flex; gap: 6px;">
                                    <asp:Button ID="btnEditar" runat="server" Text="Modificar" CommandName="Modificar" CommandArgument='<%# Eval("PlanSuscripcionId") %>' CssClass="sa-btn-secondary" style="padding: 6px 14px; font-size: 12px; width: auto;" />
                                    <asp:Button ID="btnDesactivar" runat="server" Text="Desactivar" CommandName="Desactivar" CommandArgument='<%# Eval("PlanSuscripcionId") %>' CssClass="sa-btn-primary" style="padding: 6px 14px; font-size: 12px; width: auto;"
                                        Visible='<%# (bool)Eval("Activo") %>'
                                        OnClientClick="return confirm('¿Confirma la desactivación de este plan? Dejará de estar disponible para nuevas contrataciones. Las suscripciones vigentes se mantendrán hasta su vencimiento.');" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>

</asp:Content>
