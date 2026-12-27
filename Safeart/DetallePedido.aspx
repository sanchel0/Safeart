<%@ Page Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="DetallePedido.aspx.cs" Inherits="Safeart.DetallePedido" %>
<%@ Register Src="~/Controls/CtrlConfirmar.ascx" TagPrefix="sa" TagName="CtrlConfirmar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dp-datos { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 10px 20px; margin-bottom: 20px; }
        .dp-dato span { display: block; font-size: 12px; color: var(--color-text-muted); }
        .dp-dato strong { font-size: 15px; }
        .dp-banner { padding: 12px 16px; border-radius: var(--radius-md); margin-bottom: 20px; font-weight: 700; border: 1px solid var(--color-border); }
        .dp-acciones { display: flex; gap: 10px; flex-wrap: wrap; margin-bottom: 15px; }
        .dp-panel { border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 16px; margin-bottom: 20px; }
        .tl-item { max-width: 78%; border: 1px solid var(--color-border); border-radius: var(--radius-md); padding: 12px 14px; margin-bottom: 12px; background-color: var(--color-bg-surface); }
        .tl-cliente { margin-left: auto; }
        .tl-artista { margin-right: auto; }
        .tl-sistema { margin: 0 auto 12px auto; max-width: 90%; border-style: dashed; }
        .tl-head { font-size: 14px; margin-bottom: 6px; }
        .tl-fecha { color: var(--color-text-muted); font-size: 12px; margin-left: 8px; }
        .tl-texto { white-space: pre-wrap; font-size: 14px; }
        .tl-archivos { margin-top: 8px; font-size: 13px; }
        .tl-archivos a { display: block; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="sa-layout-centered" style="align-items: flex-start; padding-top: 40px;">
        <div class="sa-card sa-card-large" style="max-width: 900px;">

            <h2 runat="server" class="sa-title">Detalle del Pedido</h2>

            <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>
            <asp:Label ID="lblExito" runat="server" CssClass="sa-alert-success" Visible="false"></asp:Label>

            <asp:Panel ID="pnlContenido" runat="server">

                <!-- Datos del pedido -->
                <!-- Datos del pedido -->
                <div class="dp-datos">
                    <div class="dp-dato"><span runat="server">Servicio</span><strong><asp:Literal ID="litServicio" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Con</span><strong><asp:Literal ID="litContraparte" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Estado</span><strong><asp:Literal ID="litEstado" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Etapa</span><strong><asp:Literal ID="litEtapa" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Monto</span><strong><asp:Literal ID="litMonto" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Creado</span><strong><asp:Literal ID="litCreado" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Cerrado</span><strong><asp:Literal ID="litCierre" runat="server" /></strong></div>
                    <div class="dp-dato"><span runat="server">Calificación</span><strong><asp:Literal ID="litCalificacion" runat="server" /></strong></div>
                </div>

                <!-- Cartel de estado final / espera -->
                <asp:Label ID="lblBanner" runat="server" CssClass="dp-banner" Visible="false" style="display: block;"></asp:Label>

                <!-- Botones de acción (solo los que corresponden al rol y estado) -->
                <div class="dp-acciones">
                    <asp:Button ID="btnAceptar" runat="server" Text="Aceptar solicitud" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnAceptar_Click" CausesValidation="false" />
                    <asp:Button ID="btnRechazar" runat="server" Text="Rechazar solicitud" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnRechazar_Click" CausesValidation="false" />
                    <asp:Button ID="btnPagar" runat="server" Text="Realizar pago" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnPagar_Click" CausesValidation="false" />
                    <asp:Button ID="btnEntregar" runat="server" Text="Presentar avance" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnEntregar_Click" CausesValidation="false" />
                    <asp:Button ID="btnAprobar" runat="server" Text="Aprobar etapa" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnAprobar_Click" CausesValidation="false" />
                    <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar pedido" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnFinalizar_Click" CausesValidation="false" />
    
                    <!-- === AQUÍ AGREGAS EL BOTÓN DE CALIFICAR === -->
                    <asp:Button ID="btnCalificar" runat="server" Text="Calificar artista" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnCalificar_Click" CausesValidation="false" />
    
                    <asp:Button ID="btnRevision" runat="server" Text="Solicitar revisión" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnRevision_Click" CausesValidation="false" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar pedido" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnCancelar_Click" CausesValidation="false" />
                    <asp:Button ID="btnDisputa" runat="server" Text="Abrir disputa" CssClass="sa-btn-secondary" style="width: auto; padding: 10px 20px;" OnClick="btnDisputa_Click" CausesValidation="false" />
                </div>

                <!-- Panel: rechazar (motivo opcional) -->
                <asp:Panel ID="pnlRechazo" runat="server" CssClass="dp-panel" Visible="false">
                    <asp:Label ID="lblMotivoRechazo" runat="server" Text="Motivo del rechazo (opcional)" AssociatedControlID="txtMotivoRechazo" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtMotivoRechazo" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="3" MaxLength="1000"></asp:TextBox>
                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnConfirmarRechazo" runat="server" Text="Confirmar rechazo" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarRechazo_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>

                <!-- Panel: entregar (mínimo 1 archivo) -->
                <asp:Panel ID="pnlEntrega" runat="server" CssClass="dp-panel" Visible="false">
                    <asp:Label ID="lblArchivosEntrega" runat="server" Text="Archivos del entregable (al menos uno)" AssociatedControlID="fuEntrega" CssClass="sa-label"></asp:Label>
                    <asp:FileUpload ID="fuEntrega" runat="server" AllowMultiple="true" CssClass="sa-input" />
                    <div style="margin-top: 12px;">
                        <asp:Label ID="lblComentarioEntrega" runat="server" Text="Comentario (opcional)" AssociatedControlID="txtComentarioEntrega" CssClass="sa-label"></asp:Label>
                        <asp:TextBox ID="txtComentarioEntrega" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="3" MaxLength="1000"></asp:TextBox>
                    </div>
                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnConfirmarEntrega" runat="server" Text="Enviar para evaluación" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarEntrega_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>

                <!-- Panel: revisión (comentario obligatorio, archivos opcionales) -->
                <asp:Panel ID="pnlRevision" runat="server" CssClass="dp-panel" Visible="false">
                    <asp:Label ID="lblComentarioRevision" runat="server" Text="Correcciones solicitadas" AssociatedControlID="txtComentarioRevision" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtComentarioRevision" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="1000"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvRevision" runat="server" ControlToValidate="txtComentarioRevision" ValidationGroup="vgRevision"
                        ErrorMessage="Debe detallar las correcciones." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <div style="margin-top: 12px;">
                        <asp:Label ID="lblArchivosRevision" runat="server" Text="Archivos de referencia (opcional)" AssociatedControlID="fuRevision" CssClass="sa-label"></asp:Label>
                        <asp:FileUpload ID="fuRevision" runat="server" AllowMultiple="true" CssClass="sa-input" />
                    </div>
                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnConfirmarRevision" runat="server" Text="Enviar solicitud de corrección" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;"
                            OnClick="btnConfirmarRevision_Click" ValidationGroup="vgRevision" />
                    </div>
                </asp:Panel>

                <!-- Panel: cancelar (motivo opcional) -->
                <asp:Panel ID="pnlCancelar" runat="server" CssClass="dp-panel" Visible="false">
                    <asp:Label ID="lblMotivoCancelar" runat="server" Text="Motivo de la cancelación (opcional)" AssociatedControlID="txtMotivoCancelar" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtMotivoCancelar" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="3" MaxLength="1000"></asp:TextBox>
                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnConfirmarCancelar" runat="server" Text="Confirmar cancelación" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarCancelar_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>

                <!-- Panel: disputa (motivo obligatorio) -->
                <asp:Panel ID="pnlDisputa" runat="server" CssClass="dp-panel" Visible="false">
                    <p runat="server" style="font-size: 13px; color: var(--color-text-muted);">Al abrir una disputa el pedido queda congelado y el dinero retenido hasta que un administrador la resuelva.</p>
                    <asp:Label ID="lblMotivoDisputa" runat="server" Text="Motivo de la disputa" AssociatedControlID="txtMotivoDisputa" CssClass="sa-label"></asp:Label>
                    <asp:TextBox ID="txtMotivoDisputa" runat="server" CssClass="sa-input" TextMode="MultiLine" Rows="4" MaxLength="1000"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDisputa" runat="server" ControlToValidate="txtMotivoDisputa" ValidationGroup="vgDisputa"
                        ErrorMessage="Debe indicar el motivo." Display="Dynamic" ForeColor="#DC2626" Font-Size="12px"></asp:RequiredFieldValidator>
                    <div style="margin-top: 12px;">
                        <asp:Button ID="btnConfirmarDisputa" runat="server" Text="Abrir disputa" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;"
                            OnClick="btnConfirmarDisputa_Click" ValidationGroup="vgDisputa" />
                    </div>
                </asp:Panel>

                <!-- PANEL DE CALIFICACIÓN (SOLO PUNTAJE) -->
                <asp:Panel ID="pnlCalificacion" runat="server" CssClass="dp-panel" Visible="false">
                    <h3 runat="server" style="font-size: 16px; margin-bottom: 10px;">Calificar experiencia</h3>
                    <p runat="server" style="font-size: 13px; color: var(--color-text-muted); margin-bottom: 12px;">El pedido ha finalizado. Por favor, selecciona una puntuación del 1 al 5 para valorar el trabajo del artista.</p>
                    
                    <div class="sa-form-group">
                        <asp:Label ID="lblPuntaje" runat="server" Text="Puntuación" AssociatedControlID="ddlPuntaje" CssClass="sa-label"></asp:Label>
                        <asp:DropDownList ID="ddlPuntaje" runat="server" CssClass="sa-input" style="max-width: 200px;">
                            <asp:ListItem Text="5 - Excelente" Value="5" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="4 - Muy bueno" Value="4"></asp:ListItem>
                            <asp:ListItem Text="3 - Bueno" Value="3"></asp:ListItem>
                            <asp:ListItem Text="2 - Regular" Value="2"></asp:ListItem>
                            <asp:ListItem Text="1 - Malo" Value="1"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div style="margin-top: 15px;">
                        <asp:Button ID="btnConfirmarCalificacion" runat="server" Text="Enviar calificación" CssClass="sa-btn-primary" style="width: auto; padding: 10px 20px;" OnClick="btnConfirmarCalificacion_Click" CausesValidation="false" />
                    </div>
                </asp:Panel>

                <!-- Línea de tiempo -->
                <h3 runat="server" style="margin: 25px 0 15px 0;">Historial del pedido</h3>

                <asp:Repeater ID="rptLinea" runat="server">
                    <ItemTemplate>
                        <div class='tl-item <%# Eval("Clase") %>'>
                            <div class="tl-head">
                                <strong><%# Server.HtmlEncode((string)Eval("Autor")) %></strong> · <%# Server.HtmlEncode((string)Eval("Titulo")) %>
                                <span class="tl-fecha"><%# Eval("FechaTexto") %></span>
                            </div>
                            <div class="tl-texto"><%# Server.HtmlEncode((string)Eval("Texto")) %></div>
                            <div class="tl-archivos">
                                <asp:Repeater ID="rptArchivos" runat="server" DataSource='<%# Eval("Archivos") %>'>
                                    <ItemTemplate>
                                        <a href='<%# ResolveUrl(Eval("UrlArchivo").ToString()) %>' download='<%# Server.HtmlEncode(Eval("NombreArchivo").ToString()) %>'>
                                            ⬇ <%# Server.HtmlEncode(Eval("NombreArchivo").ToString()) %>
                                        </a>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </asp:Panel>

            <div style="margin-top: 25px;">
                <asp:HyperLink ID="lnkVolver" runat="server" NavigateUrl="~/MisPedidos.aspx" CssClass="sa-btn-secondary" style="display: inline-block; width: auto; padding: 10px 20px;">← Volver a Mis Pedidos</asp:HyperLink>
            </div>
            <sa:CtrlConfirmar ID="ctrlConfirmar" runat="server" />
        </div>
    </div>

</asp:Content>