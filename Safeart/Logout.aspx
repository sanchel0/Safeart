<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="UI.Logout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered">
        <div class="sa-card">
            
            <h2 runat="server" class="sa-title">CERRAR SESIÓN</h2>

            <p runat="server" style="text-align: center; margin-bottom: 25px;">¿Está seguro de que desea finalizar su sesión activa en el sistema?</p>

            <!-- Mensaje de error general (ej: error en bitácora.) -->
            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

            <!-- Control B: Confirmar Cierre de Sesión -->
            <div class="sa-form-group">
                <asp:Button ID="btnConfirmarLogout" runat="server" Text="Cerrar Sesión" 
                    CssClass="sa-btn-primary" OnClick="btnConfirmarLogout_Click" />
            </div>

            <!-- Control C: Cancelar acción -->
            <div class="sa-form-group">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" 
                    CssClass="sa-btn-secondary" OnClick="btnCancelar_Click" UseSubmitBehavior="false" />
            </div>

        </div>
    </div>

</asp:Content>