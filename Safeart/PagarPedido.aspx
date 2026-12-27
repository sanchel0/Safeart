<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="PagarPedido.aspx.cs" Inherits="Safeart.PagarPedido" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .ps-modal { position: fixed; inset: 0; background: rgba(0,0,0,.55); z-index: 1000; display: flex; align-items: center; justify-content: center; padding: 16px; }
        .ps-modal-caja { background: var(--color-bg-surface); max-width: 480px; width: 100%; border-radius: var(--radius-md); padding: 28px; text-align: center; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 560px;">

            <h2 runat="server" class="sa-title">Realizar Pago</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <asp:Panel ID="pnlExito" runat="server" CssClass="ps-modal" Visible="false">
                <div class="ps-modal-caja" role="dialog" aria-modal="true">
                    <div style="font-size: 42px; color: #16A34A;">✔</div>
                    <h3 runat="server" style="margin: 8px 0;">¡Pago realizado correctamente!</h3>
                    <p style="color: var(--color-text-muted); font-size: 14px;"><asp:Literal ID="litMsgPrincipal" runat="server" /></p>
                    <p style="font-size: 14px;">
    <asp:Literal ID="litMsgCorreo" runat="server" /><span runat="server">Tu factura ya se encuentra disponible para descargar en tu sección de Mis Finanzas.</span></p>
                    <div style="display: flex; flex-direction: column; gap: 10px; margin-top: 20px;">
                        <asp:HyperLink ID="lnkComprobante" runat="server" Target="_blank" rel="noopener" CssClass="sa-btn-primary"
                            style="display: block; text-decoration: none;">Ver / Descargar Factura</asp:HyperLink>
                        <asp:HyperLink ID="lnkVolverExito" runat="server" CssClass="sa-btn-secondary"
                            style="display: block; text-decoration: none;"></asp:HyperLink>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlFormulario" runat="server" Visible="false">

                <!-- Resumen del pedido -->
                <div style="border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 14px; margin-bottom: 20px;">
                    <div style="font-weight: 700; color: var(--color-primary); font-size: 18px; margin-bottom: 8px;">
                        <asp:Literal ID="litServicio" runat="server" />
                    </div>
                    <div style="color: var(--color-text-muted); font-size: 14px; line-height: 1.7;">
                        <div><strong runat="server">Pedido Nº:</strong> <asp:Literal ID="litPedidoId" runat="server" /></div>
                        <div><strong runat="server">Artista:</strong> <asp:Literal ID="litArtista" runat="server" /></div>
                        <div><strong runat="server">Subtotal:</strong> <asp:Literal ID="litNeto" runat="server" /></div>
                        <div><strong runat="server">IVA (21%):</strong> <asp:Literal ID="litIva" runat="server" /></div>
                        <div style="font-weight: 700;"><strong runat="server">Total a pagar:</strong> <asp:Literal ID="litMonto" runat="server" /></div>
                    </div>
                </div>

                <!-- Medio de pago -->
                <div class="sa-form-group">
                    <asp:Label ID="lblMedio" runat="server" Text="Medio de pago" AssociatedControlID="ddlMedio" CssClass="sa-label"></asp:Label>
                    <asp:DropDownList ID="ddlMedio" runat="server" CssClass="sa-input">
                        <asp:ListItem Text="Tarjeta de crédito" Value="TarjetaCredito" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Tarjeta de débito" Value="TarjetaDebito"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <!-- Número (sin ViewState: no queremos el número guardado en la página) -->
                <div class="sa-form-group">
                    <asp:Label ID="lblNumero" runat="server" Text="Número de tarjeta" AssociatedControlID="txtNumero" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtNumero" runat="server" CssClass="sa-input" MaxLength="23" EnableViewState="false"
                        AutoCompleteType="Disabled" placeholder="0000 0000 0000 0000"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNumero" runat="server" ControlToValidate="txtNumero"
                        ErrorMessage="El número de tarjeta es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revNumero" runat="server" ControlToValidate="txtNumero"
                        ValidationExpression="^[\d\s\-]{13,23}$"
                        ErrorMessage="El número de tarjeta no es válido" Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                </div>

                <div class="sa-form-group">
                    <asp:Label ID="lblTitular" runat="server" Text="Titular de la tarjeta" AssociatedControlID="txtTitular" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtTitular" runat="server" CssClass="sa-input" MaxLength="100" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvTitular" runat="server" ControlToValidate="txtTitular"
                        ErrorMessage="El titular es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                </div>

                <div style="display: flex; gap: 16px;">
                    <div class="sa-form-group" style="flex: 1;">
                        <asp:Label ID="lblVencimiento" runat="server" Text="Vencimiento (MM/AA)" AssociatedControlID="txtVencimiento" CssClass="sa-label"></asp:Label>
                        <asp:TextBox ID="txtVencimiento" runat="server" CssClass="sa-input" MaxLength="5" AutoCompleteType="Disabled" placeholder="MM/AA"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvVencimiento" runat="server" ControlToValidate="txtVencimiento"
                            ErrorMessage="El vencimiento es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revVencimiento" runat="server" ControlToValidate="txtVencimiento"
                            ValidationExpression="^(0[1-9]|1[0-2])\/\d{2}$"
                            ErrorMessage="Formato MM/AA" Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                    </div>
                    <div class="sa-form-group" style="flex: 1;">
                        <asp:Label ID="lblCvv" runat="server" Text="Código de seguridad" AssociatedControlID="txtCvv" CssClass="sa-label"></asp:Label>
                        <asp:TextBox ID="txtCvv" runat="server" CssClass="sa-input" TextMode="Password" MaxLength="4" EnableViewState="false" AutoCompleteType="Disabled"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCvv" runat="server" ControlToValidate="txtCvv"
                            ErrorMessage="El código es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revCvv" runat="server" ControlToValidate="txtCvv"
                            ValidationExpression="^\d{3,4}$"
                            ErrorMessage="3 o 4 dígitos" Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RegularExpressionValidator>
                    </div>
                </div>

                <p runat="server" style="color: var(--color-text-muted); font-size: 13px; margin-bottom: 20px;">El dinero queda retenido por SafeArt y se libera al artista recién cuando usted finaliza el pedido. SafeArt no guarda el número de tarjeta ni el código de seguridad.</p>

                <div class="sa-form-group">
                    <asp:Button ID="btnPagar" runat="server" Text="Pagar" CssClass="sa-btn-primary" OnClick="btnPagar_Click"
    UseSubmitBehavior="false" />
                </div>

                <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                    <asp:Button ID="btnCancelar" runat="server" Text="Volver al pedido" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>

            </asp:Panel>

            <!-- Salida cuando el pedido no se puede pagar -->
            <asp:Panel ID="pnlVolver" runat="server" Visible="false" style="text-align: center; margin-top: 20px;">
                <asp:HyperLink ID="lnkVolver" runat="server" NavigateUrl="~/MisPedidos.aspx" CssClass="sa-btn-secondary" style="display: inline-block; width: auto; padding: 10px 20px;">Volver a Mis Pedidos</asp:HyperLink>
            </asp:Panel>

        </div>
    </div>

</asp:Content>
