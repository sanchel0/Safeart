<%@ Page Title="Página no encontrada" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="NotFound.aspx.cs" Inherits="Safeart.NotFound" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .sa-card-error {
            text-align: center;
        }
        .sa-error-icon {
            font-size: 48px;
            margin-bottom: 10px;
            display: block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sa-layout-centered">
        <div class="sa-card sa-card-error" style="max-width: 500px; width: 100%;">
            
            <span class="sa-error-icon">🔍</span>
            
            <h1 runat="server" class="display-4 fw-bold mb-2">404</h1>
            
            <h2 runat="server" class="sa-title mb-3" data-translate="Lbl_Error404Titulo">Página no encontrada</h2>
            
            <div class="mb-4">
                <p runat="server" class="text-muted" style="margin-bottom: 10px;" data-translate="Lbl_Error404Desc">Lo sentimos, la página que estás buscando no existe.
                </p>
            </div>

            <%--<asp:Button ID="btnVolverInicio" runat="server" 
                        Text="Volver al Inicio" 
                        CssClass="sa-btn-primary w-100" 
                        OnClick="btnVolverInicio_Click" 
                        CausesValidation="false" />--%>
            <a runat="server" href="/Index.aspx" class="sa-btn-primary w-100 d-inline-block text-decoration-none">Volver al Inicio</a>
        </div>
    </div>
</asp:Content>