<%@ Page Title="Política de Privacidad" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Privacidad.aspx.cs" Inherits="Safeart.Privacidad" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sa-pub-page sa-pub-legal">
        <h1 runat="server">Política de Privacidad</h1>
        <p><em runat="server">Última actualización: noviembre de 2026</em></p>

        <h2 runat="server">1. Introducción</h2>
        <p runat="server">En SafeArt nos comprometemos a proteger la información de nuestros usuarios. Esta política explica qué datos recopilamos, para qué los usamos y cómo los resguardamos.</p>

        <h2 runat="server">2. Datos que recopilamos</h2>
        <ul>
            <li runat="server">Datos de cuenta: nombre de usuario, correo electrónico y contraseña.</li>
            <li runat="server">Datos de actividad: pedidos, entregas, validaciones, disputas y movimientos dentro de la Plataforma.</li>
            <li runat="server">Datos técnicos: registros de eventos con fines de auditoría y seguridad.</li>
        </ul>

        <h2 runat="server">3. Datos de pago</h2>
        <p runat="server">SafeArt no almacena datos sensibles de pago. No se guardan números de tarjetas de crédito o débito, códigos de seguridad ni datos bancarios completos. Los cobros se procesan a través de un proveedor de pagos autorizado.</p>

        <h2 runat="server">4. Cifrado y protección</h2>
        <ul>
            <li runat="server">Las contraseñas se almacenan cifradas (hash), nunca en texto plano.</li>
            <li runat="server">Los correos electrónicos se almacenan cifrados.</li>
            <li runat="server">Mantenemos registros de auditoría para detectar usos indebidos y garantizar trazabilidad.</li>
            <li runat="server">Realizamos respaldos periódicos de la información para resguardar su integridad.</li>
        </ul>

        <h2 runat="server">5. Finalidad del tratamiento</h2>
        <ul>
            <li runat="server">Gestionar tu cuenta y autenticarte.</li>
            <li runat="server">Procesar pedidos, validaciones por etapas y custodia de fondos.</li>
            <li runat="server">Gestionar disputas y brindar soporte.</li>
            <li runat="server">Mejorar la seguridad y el funcionamiento de la Plataforma.</li>
        </ul>

        <h2 runat="server">6. Compartición de datos</h2>
        <p runat="server">No vendemos ni cedemos tus datos personales a terceros. Solo se comparte la información estrictamente necesaria entre Cliente y Artista para ejecutar el servicio contratado, o cuando una autoridad competente lo requiera.</p>

        <h2 runat="server">7. Derechos del usuario</h2>
        <p runat="server">Podés solicitar el acceso, la rectificación o la eliminación de tus datos personales. Conforme a la Ley 25.326 de Protección de Datos Personales de Argentina, el titular puede ejercer estos derechos de forma gratuita a intervalos no inferiores a seis meses.</p>

        <h2 runat="server">8. Cookies y sesión</h2>
        <p runat="server">Utilizamos únicamente los elementos de sesión necesarios para mantenerte autenticado y recordar tu idioma de preferencia.
        </p>

        <%--<h2>9. Cambios en esta política</h2>
        <p>
            Podemos actualizar esta política en cualquier momento. Los cambios se publicarán en esta misma página.
        </p>

        <h2>10. Aviso sobre el alcance de esta versión</h2>
        <p>
            Esta Plataforma es un proyecto académico con fines demostrativos.
        </p>--%>

        <div class="sa-pub-hero-actions">
            <a runat="server" href="Index.aspx" class="sa-pub-btn sa-pub-btn-outline">Volver al inicio</a>
            <a runat="server" href="Terminos.aspx" class="sa-pub-btn sa-pub-btn-outline">Términos y Condiciones</a>
        </div>
    </div>
</asp:Content>
