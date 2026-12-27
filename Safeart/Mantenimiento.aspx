<%@ Page Title="Mantenimiento" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Mantenimiento.aspx.cs" Inherits="Safeart.Mantenimiento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .sa-card-error {
            border-color: var(--color-warning-border, #f5c6cb);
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
            
            <span class="sa-error-icon">⚠️</span>
            
            <h2 runat="server" class="sa-title mb-3">Estamos experimentando inconvenientes</h2>
            
            <div class="mb-4">
                <p runat="server" class="text-muted" style="margin-bottom: 10px;">Lo sentimos, ha ocurrido un problema. Por favor, intenta nuevamente en unos minutos.</p>
            </div>

            <asp:HyperLink ID="hlVolver" runat="server" NavigateUrl="~/Index.aspx" CssClass="text-muted small" style="text-decoration: underline;">Ir al inicio</asp:HyperLink>

        </div>
    </div>
</asp:Content>