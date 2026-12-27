<%@ Page Title="Sobre Nosotros" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SobreNosotros.aspx.cs" Inherits="Safeart.SobreNosotros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sa-pub-page">
        <h1 runat="server">Sobre Nosotros</h1>

        <section class="sa-pub-block">
            <h2 runat="server">¿Quiénes somos?</h2>
            <p runat="server">SafeArt es una empresa de base tecnológica especializada en el desarrollo de soluciones integrales y servicios digitales de seguridad transaccional, con foco en la integridad de los datos para el sector de contenidos digitales. Nos define una cultura de innovación constante y una agilidad operativa sustentada en metodologías ágiles como Scrum y Kanban, que nos permite responder con flexibilidad a las dinámicas del mercado.</p>
            <p runat="server">Diseñamos infraestructura técnica para automatizar flujos de pago, garantizar la transferencia segura de activos y crear entornos auditables que blindan las operaciones frente a riesgos transaccionales. Lo hacemos con una arquitectura que equilibra robustez y agilidad: motores de datos relacionales, cifrado de vanguardia y protocolos de identidad digital sobre infraestructura cloud.</p>
        </section>

        <section class="sa-pub-block">
            <h2 runat="server">¿Qué problema resolvemos?</h2>
            <p runat="server">SafeArt nace para resolver las deficiencias de seguridad y la falta de confianza que afectan a las transacciones en la Creator Economy. Operamos como una firma de intermediación técnica que facilita la contratación de servicios artísticos a medida entre artistas independientes y sus clientes.</p>
            <p><%= Traducir("Los artistas prestan un servicio de creación de activos digitales personalizados (ilustraciones, modelado 3D, diseño conceptual). El valor no está solo en el archivo final, sino en un proceso de trabajo adaptado a las especificaciones de cada cliente. A diferencia de un comercio electrónico de productos terminados, el cliente interviene mediante") %> <strong><%= Traducir("validaciones por etapas") %></strong> <%= Traducir("para verificar el cumplimiento técnico de cada entrega.") %></p>
            <p><%= Traducir("Para garantizarlo contamos con un sistema de") %> <strong><%= Traducir("custodia de fondos (Escrow)") %></strong>: <%= Traducir("retiene el dinero de forma segura y solo lo libera al artista cuando el cliente valida la conformidad del trabajo. Por esta infraestructura de seguridad y la intermediación en el proceso, cobramos una comisión sobre cada transacción concretada.") %></p>
        </section>

        <div class="sa-pub-cards">
            <div class="sa-pub-card">
                <h2 runat="server">Misión</h2>
                <p runat="server">Transformar la informalidad de la Creator Economy en acuerdos transparentes, eficientes y protegidos, mediante soluciones integrales de seguridad transaccional e intermediación digital. A través de la plataforma SafeArt aplicamos validación por etapas y custodia de fondos (Escrow) para garantizar el cumplimiento de servicios artísticos a medida. Nuestra identidad se basa en la agilidad, la innovación técnica y la disciplina operativa, asegurando que la tecnología sea el motor de confianza que protege el trabajo de los artistas independientes y la inversión de sus clientes.</p>
            </div>
            <div class="sa-pub-card">
                <h2 runat="server">Visión</h2>
                <p runat="server">Ser la empresa de base tecnológica referente en Latinoamérica en seguridad y gestión de transacciones para la Creator Economy. Aspiramos a consolidar y expandir nuestra plataforma en la región, liderando el sector mediante estándares de confianza digital que permitan a miles de creadores independientes profesionalizar su trabajo, escalar su actividad y operar comercialmente sin riesgos informales.</p>
            </div>
        </div>

        <section class="sa-pub-block">
            <h2 runat="server">Nuestros valores</h2>
            <ul>
                <li><strong><%= Traducir("Confianza:") %></strong> <%= Traducir("la tecnología al servicio de acuerdos transparentes.") %></li>
                <li><strong><%= Traducir("Innovación técnica:") %></strong> <%= Traducir("mejora continua de nuestra infraestructura.") %></li>
                <li><strong><%= Traducir("Disciplina operativa:") %></strong> <%= Traducir("procesos claros, auditables y trazables.") %></li>
            </ul>
        </section>

        <section class="sa-pub-block">
            <h2 runat="server">Contacto</h2>
            <p runat="server">¿Tenés alguna duda o querés hacernos una consulta? Escribinos directamente a nuestro correo de soporte y te responderemos a la brevedad:</p>
            <p>
                <strong runat="server">Correo electrónico:</strong> 
                <a href="mailto:safeart.soporte@gmail.com">safeart.soporte@gmail.com</a>
            </p>
        </section>

        <div class="sa-pub-hero-actions">
            <a runat="server" href="Index.aspx" class="sa-pub-btn sa-pub-btn-outline">Volver al inicio</a>
            <a runat="server" href="BuscarServicios.aspx" class="sa-pub-btn sa-pub-btn-primary">Ver Catálogo</a>
        </div>
    </div>
</asp:Content>
