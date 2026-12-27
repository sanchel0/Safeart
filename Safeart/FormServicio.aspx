<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="FormServicio.aspx.cs" Inherits="Safeart.FormServicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 480px;">

            <!-- Título dinámico (Alta o Modificación) -->
            <h2 runat="server" class="sa-title"><asp:Literal ID="litTituloForm" runat="server" /></h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <div class="sa-form-group">
                <asp:Label ID="lblTitulo" runat="server" Text="Título" AssociatedControlID="txtTitulo" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTitulo" runat="server" ControlToValidate="txtTitulo"
                    ErrorMessage="El título es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblCategoria" runat="server" Text="Categoría" AssociatedControlID="ddlCategoria" CssClass="sa-label"></asp:Label>
                <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="sa-input"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvCategoria" runat="server" ControlToValidate="ddlCategoria"
                    InitialValue="" ErrorMessage="Seleccione una categoría." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblDescripcion" runat="server" Text="Descripción" AssociatedControlID="txtDescripcion" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txtDescripcion"
                    ErrorMessage="La descripción es obligatoria." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblPrecio" runat="server" Text="Precio Base" AssociatedControlID="txtPrecio" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtPrecio" runat="server" CssClass="sa-input"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPrecio" runat="server" ControlToValidate="txtPrecio"
                    ErrorMessage="El precio base es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                <asp:HiddenField ID="hfComision" runat="server" />
                <asp:Panel ID="pnlComision" runat="server" Visible="false"
                    style="margin-top: 8px; font-size: 12px; color: var(--color-text-muted); line-height: 1.5;">
                    <asp:Literal ID="litAvisoComision" runat="server" />
                    <div id="estimacionNeto" style="margin-top: 6px; font-weight: 600; color: var(--color-primary);"></div>
                </asp:Panel>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblTiempo" runat="server" Text="Tiempo estimado (días, opcional)" AssociatedControlID="txtTiempo" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtTiempo" runat="server" CssClass="sa-input" TextMode="Number"></asp:TextBox>
            </div>

            <div class="sa-form-group" style="margin-top: 15px;">
                <asp:CheckBox ID="chkActivo" runat="server" Text=" Activo (visible en el catálogo)" Checked="true" />
            </div>

            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="sa-btn-primary" OnClick="btnGuardar_Click" />
            </div>

            <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

    <script type="text/javascript">
        (function () {
            var txt = document.getElementById('<%= txtPrecio.ClientID %>');
        var hf = document.getElementById('<%= hfComision.ClientID %>');
    var out = document.getElementById('estimacionNeto');
        var prefijoNeto = '<%= System.Web.HttpUtility.JavaScriptStringEncode(Traducir("Recibirías aprox.: ")) %>';
        if (!txt || !hf || !out) return;

        function parse(v) {
            v = (v || '').replace(/\s/g, '');
            if (v.indexOf(',') >= 0) v = v.replace(/\./g, '').replace(',', '.');
            return parseFloat(v);
        }
        function actualizar() {
            var precio = parse(txt.value), pct = parseFloat(hf.value);
            if (isNaN(precio) || precio <= 0 || isNaN(pct)) { out.textContent = ''; return; }
            var recibe = precio - Math.round(precio * pct) / 100;
            out.textContent = prefijoNeto +
                recibe.toLocaleString('es-AR', { style: 'currency', currency: 'ARS' });
        }
        txt.addEventListener('input', actualizar);
        actualizar();
    })();
    </script>

</asp:Content>
