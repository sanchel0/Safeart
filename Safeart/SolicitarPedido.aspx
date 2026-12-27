<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="SolicitarPedido.aspx.cs" Inherits="Safeart.SolicitarPedido" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 560px;">

            <h2 runat="server" class="sa-title">Solicitar Servicio</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <asp:Panel ID="pnlFormulario" runat="server" Visible="false">

                <!-- Resumen del servicio -->
                <div style="border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 14px; margin-bottom: 20px;">
                    <div style="font-weight: 700; color: var(--color-primary); font-size: 18px; margin-bottom: 8px;">
                        <asp:Literal ID="litTitulo" runat="server" />
                    </div>
                    <div style="color: var(--color-text-muted); font-size: 14px; line-height: 1.7;">
                        <div><strong runat="server">Categoría:</strong> <asp:Literal ID="litCategoria" runat="server" /></div>
                        <div><strong runat="server">Artista:</strong> <asp:Literal ID="litArtista" runat="server" /></div>
                        <div><strong runat="server">Precio:</strong> <asp:Literal ID="litPrecio" runat="server" /></div>
                        <div><strong runat="server">Tiempo estimado:</strong> <asp:Literal ID="litDias" runat="server" /></div>
                    </div>
                </div>

                <!-- Descripción del trabajo -->
                <div class="sa-form-group">
                    <asp:Label ID="lblDescripcion" runat="server" Text="Describa el trabajo que necesita" AssociatedControlID="txtDescripcion" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtDescripcion" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="6" MaxLength="1000"
                        placeholder="Detalle qué necesita, estilo, formato, referencias, etc."></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txtDescripcion"
                        ErrorMessage="La descripción es obligatoria." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="cvLargo" runat="server" ControlToValidate="txtDescripcion"
                        OnServerValidate="cvLargo_ServerValidate"
                        ErrorMessage="La descripción no puede superar los 1000 caracteres." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:CustomValidator>
                </div>

                <p runat="server" style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 20px;">Al enviar la solicitud no se realiza ningún cobro. El artista debe aceptarla primero y recién después podrá pagar desde el detalle del pedido.</p>

                <div class="sa-form-group">
                    <asp:Button ID="btnEnviar" runat="server" Text="Enviar Solicitud" CssClass="sa-btn-primary" OnClick="btnEnviar_Click" />
                </div>

                <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>

            </asp:Panel>

            <!-- Salida cuando el servicio no está disponible -->
            <asp:Panel ID="pnlVolver" runat="server" Visible="false" style="text-align: center; margin-top: 20px;">
                <asp:HyperLink ID="lnkVolver" runat="server" NavigateUrl="~/BuscarServicios.aspx" CssClass="sa-btn-secondary" style="display: inline-block; width: auto; padding: 10px 20px;">Volver a servicios</asp:HyperLink>
            </asp:Panel>

        </div>
    </div>

</asp:Content>