<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="Safeart.Index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO -->
    <section class="sa-pub-hero">
        <h1 runat="server" class="sa-pub-hero-title"><%= Traducir("Bienvenido a ") %><span class="sa-brand-safe">SAFE</span><span class="sa-brand-art">art</span></h1>
        <p runat="server" class="sa-pub-hero-subtitle">Conectando el arte y los servicios de forma segura.</p>
        <p runat="server" class="sa-pub-hero-text">La plataforma para contratar artistas independientes con total transparencia: tu dinero queda en custodia y solo se libera cuando validás el trabajo.</p>
        <div runat="server" class="sa-pub-hero-actions">
            <a href="BuscarServicios.aspx" class="sa-pub-btn sa-pub-btn-primary"><%= Traducir("Ver Catálogo de Servicios") %></a>
            <a href="BuscarArtistas.aspx" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Explorar Artistas") %></a>
            <a href="Registro.aspx" id="btnRegistro" runat="server" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Registrate ahora") %></a>
            <a href="Login.aspx" id="btnLogin" runat="server" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Iniciar Sesión") %></a>
        </div>
    </section>

    <!-- CÓMO FUNCIONA -->
    <section class="sa-pub-section">
        <h2 class="sa-pub-section-title"><%= Traducir("¿Cómo funciona?") %></h2>
        <div class="sa-pub-cards">
            <div class="sa-pub-card">
                <div class="sa-pub-card-number"><%= Traducir("1") %></div>
                <h3><%= Traducir("Elegí un servicio") %></h3>
                <p runat="server">Explorá el catálogo y contratá ilustraciones o diseño conceptual a medida.</p>
            </div>
            <div class="sa-pub-card">
                <div class="sa-pub-card-number"><%= Traducir("2") %></div>
                <h3><%= Traducir("Fondos en custodia") %></h3>
                <p runat="server">Tu pago queda retenido de forma segura (Escrow).</p>
            </div>
            <div class="sa-pub-card">
                <div class="sa-pub-card-number"><%= Traducir("3") %></div>
                <h3><%= Traducir("Validá por etapas") %></h3>
                <p runat="server">Revisás cada entrega y verificás que cumpla con lo acordado.</p>
            </div>
            <div class="sa-pub-card">
                <div class="sa-pub-card-number"><%= Traducir("4") %></div>
                <h3><%= Traducir("Liberación del pago") %></h3>
                <p runat="server">Cuando das tu conformidad, el dinero se libera al artista. Si hay un problema, existe la gestión de disputas.</p>
            </div>
        </div>
    </section>

    <!-- POR QUÉ SAFEART -->
    <section class="sa-pub-section sa-pub-section-alt">
        <h2 class="sa-pub-section-title"><%= Traducir("¿Por qué SafeArt?") %></h2>
        <div class="sa-pub-cards">
            <div class="sa-pub-card">
                <h3><%= Traducir("Pagos protegidos") %></h3>
                <p runat="server">Custodia de fondos hasta que el trabajo es validado.</p>
            </div>
            <div class="sa-pub-card">
                <h3><%= Traducir("Procesos auditables") %></h3>
                <p runat="server">Cada acción queda registrada para mayor trazabilidad y confianza.</p>
            </div>
            <div class="sa-pub-card">
                <h3><%= Traducir("Datos resguardados") %></h3>
                <p runat="server">Tus contraseñas y correos se almacenan cifrados.</p>
            </div>
        </div>
        <div class="sa-pub-hero-actions">
            <a href="SobreNosotros.aspx" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Conocé más sobre nosotros") %></a>
        </div>
    </section>

</asp:Content>