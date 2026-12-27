<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="FormObra.aspx.cs" Inherits="Safeart.FormObra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card" style="max-width: 480px;">

            <!-- Título dinámico (Carga o Modificación) -->
            <h2 runat="server" class="sa-title"><asp:Literal ID="litTituloForm" runat="server" /></h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <!-- Vista previa (solo en modo modificación) -->
            <asp:Panel ID="pnlPreview" runat="server" Visible="false" CssClass="sa-form-group">
                <asp:Image ID="imgPreview" runat="server"
                    style="width: 100%; max-height: 260px; object-fit: contain; border: 1px solid var(--color-border); border-radius: var(--radius-md); background-color: var(--color-bg-app);" />
            </asp:Panel>

            <!-- Selector de archivo (solo en modo carga) -->
            <asp:Panel ID="pnlArchivo" runat="server" CssClass="sa-form-group">
                <asp:Label ID="lblArchivo" runat="server" Text="Archivo (JPG, PNG, GIF o WEBP - máx. 5 MB)" AssociatedControlID="fuArchivo" CssClass="sa-label"></asp:Label>
                <asp:FileUpload ID="fuArchivo" runat="server" CssClass="sa-input" accept=".jpg,.jpeg,.png,.gif,.webp" />
            </asp:Panel>

            <div class="sa-form-group">
                <asp:Label ID="lblTitulo" runat="server" Text="Título" AssociatedControlID="txtTitulo" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="sa-input" MaxLength="100"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTitulo" runat="server" ControlToValidate="txtTitulo"
                    ErrorMessage="El título es obligatorio." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
            </div>

            <div class="sa-form-group">
                <asp:Label ID="lblDescripcion" runat="server" Text="Descripción (opcional)" AssociatedControlID="txtDescripcion" CssClass="sa-label"></asp:Label>
                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
            </div>

            <div class="sa-form-group" style="margin-top: 25px;">
                <asp:Button ID="btnGuardar" runat="server" Text="Confirmar Carga" CssClass="sa-btn-primary" OnClick="btnGuardar_Click" />
            </div>

            <div class="sa-form-group" style="text-align: center; margin-top: 10px;">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

</asp:Content>
