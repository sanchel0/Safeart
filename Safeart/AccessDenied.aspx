<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="AccessDenied.aspx.cs" Inherits="Safeart.AccessDenied" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .sa-card-error {
            border-color: var(--color-danger-border);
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
        <div class="sa-card sa-card-error">
            
            <span class="sa-error-icon">⛔</span>
            
            <h2 class="sa-title" style="color: var(--color-danger-text);"><%= Traducir("Acceso denegado") %></h2>
            
            <div class="sa-alert-error" style="margin-bottom: 25px;">
                <p style="margin: 0;"><%= Traducir("No tienes permiso para acceder a esta página.") %></p>
            </div>

            <asp:HyperLink ID="hlVolver" runat="server" NavigateUrl="Index.aspx" CssClass="sa-btn-primary" style="display: block; text-decoration: none;">
               <%= Traducir("Volver al menú") %>
            </asp:HyperLink>

        </div>
    </div>

</asp:Content>