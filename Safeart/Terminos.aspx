<%@ Page Title="Términos y Condiciones" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Terminos.aspx.cs" Inherits="Safeart.Terminos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="sa-pub-page sa-pub-legal">
        <h1 runat="server"><%= Traducir("Términos y Condiciones de Uso") %></h1>
        <p runat="server"><em runat="server">Última actualización: noviembre de 2026</em></p>

        <h2 runat="server"><%= Traducir("1. Aceptación de los términos") %></h2>
        <p runat="server">Al acceder y utilizar el sitio SafeArt (en adelante, "la Plataforma") se entiende que el usuario conoce y acepta estos Términos y Condiciones. Si no está de acuerdo con ellos, debe abstenerse de utilizar la Plataforma.</p>

        <h2 runat="server"><%= Traducir("2. Naturaleza del servicio") %></h2>
        <p runat="server">SafeArt es una plataforma de intermediación técnica que facilita la contratación de servicios artísticos a medida entre artistas independientes ("Artistas") y sus clientes ("Clientes"). SafeArt no es parte del contrato artístico: provee la infraestructura de seguridad, validación por etapas y custodia de fondos.</p>

        <h2 runat="server"><%= Traducir("3. Registro y cuenta") %></h2>
        <ul runat="server">
            <li><%= Traducir("El usuario debe brindar información veraz y mantenerla actualizada.") %></li>
            <li><%= Traducir("Es responsable de la confidencialidad de sus credenciales y de toda actividad realizada con su cuenta.") %></li>
            <li><%= Traducir("SafeArt puede suspender cuentas ante usos indebidos o incumplimientos de estos términos.") %></li>
        </ul>

        <h2 runat="server"><%= Traducir("4. Funcionamiento de la contratación") %></h2>
        <ul runat="server">
            <li><%= Traducir("El Cliente contrata un servicio del catálogo y define las especificaciones del trabajo.") %></li>
            <li runat="server">El pago queda retenido en custodia (Escrow) durante la ejecución del trabajo.</li>
            <li><%= Traducir("El Artista realiza entregas por etapas, que el Cliente debe validar o rechazar fundadamente.") %></li>
            <li><%= Traducir("Una vez validada la conformidad, los fondos se liberan al Artista.") %></li>
        </ul>

        <h2 runat="server"><%= Traducir("5. Custodia de fondos y comisión") %></h2>
        <p runat="server">Los fondos permanecen retenidos hasta la validación del trabajo. Por la provisión de la infraestructura y la intermediación, SafeArt cobra una comisión sobre cada transacción concretada, informada antes de confirmar la contratación.</p>

        <h2 runat="server"><%= Traducir("6. Disputas") %></h2>
        <p runat="server">Ante desacuerdos entre Cliente y Artista, cualquiera de las partes puede iniciar una disputa. SafeArt analizará la información registrada en la Plataforma (entregas, validaciones, comunicaciones) y resolverá conforme a los acuerdos establecidos.</p>

        <h2 runat="server"><%= Traducir("7. Propiedad intelectual") %></h2>
        <ul runat="server">
            <li><%= Traducir("Las obras nacen protegidas a favor del Artista que las crea (Ley 11.723). SafeArt no adquiere derechos sobre ellas: solo puede mostrarlas y gestionarlas dentro de la Plataforma mientras dura el pedido.") %></li>
            <li><%= Traducir("Cuando el Cliente aprueba la entrega final y se liberan los fondos, el Artista cede al Cliente los derechos patrimoniales de uso sobre el entregable final. Esta cesión es automática y no requiere un acuerdo adicional.") %></li>
            <li><%= Traducir("Hasta que se apruebe la entrega y se libere el pago, el Cliente no puede usar los avances ni los borradores del trabajo.") %></li>
            <li><%= Traducir("Los derechos morales del Artista (autoría e integridad de la obra) son inalienables y no se ceden. El Artista podrá exhibir la obra en su portfolio profesional.") %></li>
            <li><%= Traducir("El Artista declara que la obra es original y que no infringe derechos de terceros.") %></li>
            <li><%= Traducir("Los contenidos, marcas y software de SafeArt son propiedad de la empresa y no pueden utilizarse sin autorización.") %></li>
        </ul>

        <h2 runat="server"><%= Traducir("8. Conductas prohibidas") %></h2>
        <ul runat="server">
            <li><%= Traducir("Realizar pagos o acuerdos por fuera de la Plataforma para eludir la custodia o la comisión.") %></li>
            <li><%= Traducir("Suplantar identidades o brindar datos falsos.") %></li>
            <li><%= Traducir("Subir contenido ilegal, ofensivo o que infrinja derechos de terceros.") %></li>
            <li><%= Traducir("Intentar vulnerar la seguridad o el funcionamiento del sitio.") %></li>
        </ul>

        <h2 runat="server"><%= Traducir("9. Limitación de responsabilidad") %></h2>
        <p runat="server">SafeArt no garantiza la disponibilidad ininterrumpida del servicio ni se responsabiliza por daños derivados de un uso indebido de la Plataforma o de incumplimientos entre las partes, más allá de lo previsto por la ley.</p>

        <%--<h2><%= Traducir("10. Modificaciones") %></h2>
        <p>
            SafeArt puede modificar estos términos en cualquier momento. El uso continuado de la Plataforma implica la
            aceptación de los cambios.
        </p>--%>

<%--        <h2><%= Traducir("11. Aviso sobre el alcance de esta versión") %></h2>
        <p>
            Esta Plataforma es un proyecto académico con fines demostrativos. Los flujos de pago son simulados y no se
            procesan transacciones económicas reales.
        </p>--%>

        <div class="sa-pub-hero-actions">
            <a runat="server" href="Index.aspx" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Volver al inicio") %></a>
            <a runat="server" href="Privacidad.aspx" class="sa-pub-btn sa-pub-btn-outline"><%= Traducir("Política de Privacidad") %></a>
        </div>
    </div>
</asp:Content>
