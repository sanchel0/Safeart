<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlLogout.ascx.cs" Inherits="Safeart.CtrlLogout" %>

<style>
    .sa-logout-trigger {
        background: none; border: none; cursor: pointer; font: inherit; padding: 0;
    }
    .sa-modal-overlay {
        display: none; position: fixed; inset: 0; z-index: 9999;
        background: rgba(0,0,0,.55); align-items: center; justify-content: center;
    }
    .sa-modal-overlay.sa-modal-open { display: flex; }
    .sa-modal-box {
        background: var(--color-bg-surface, #fff); color: var(--color-text, #222);
        border: 1px solid var(--color-border, #ddd); border-radius: var(--radius-md, 8px);
        box-shadow: var(--shadow-card, 0 4px 16px rgba(0,0,0,.25));
        padding: 25px; width: 90%; max-width: 380px; text-align: center;
    }
    .sa-modal-box h3 { margin: 0 0 10px 0; color: var(--color-primary, #0a2540); }
    .sa-modal-box p  { margin: 0 0 20px 0; }
    .sa-modal-actions { display: flex; flex-direction: column; gap: 10px; }
</style>

<!-- Disparador (reemplaza al antiguo <a id="aLogout">) -->
<button type="button" id="btnAbrirLogout" runat="server" class="sa-nav-link sa-logout-trigger">Cerrar Sesión</button>

<!-- Modal de confirmación -->
<div id="modalLogout" runat="server" class="sa-modal-overlay" clientidmode="Static">
    <div class="sa-modal-box">
        <h3><%= Traducir("CERRAR SESIÓN") %></h3>
        <p><%= Traducir("¿Está seguro de que desea finalizar su sesión activa en el sistema?") %></p>

        <asp:Label ID="lblError" runat="server" CssClass="sa-alert-error" Visible="false"></asp:Label>

        <div class="sa-modal-actions">
            <asp:Button ID="btnConfirmarLogout" runat="server" Text="Cerrar Sesión"
                CssClass="sa-btn-primary" OnClick="btnConfirmarLogout_Click" CausesValidation="false" />
            <button type="button" id="btnCancelarLogout" runat="server" class="sa-btn-secondary">Cancelar</button>
        </div>
    </div>
</div>

<script type="text/javascript">
    (function () {
        var modal = document.getElementById('<%= modalLogout.ClientID %>');
        document.getElementById('<%= btnAbrirLogout.ClientID %>').addEventListener('click', function () {
            modal.classList.add('sa-modal-open');
        });
        document.getElementById('<%= btnCancelarLogout.ClientID %>').addEventListener('click', function () {
            modal.classList.remove('sa-modal-open');
        });
        modal.addEventListener('click', function (e) {
            if (e.target === modal) modal.classList.remove('sa-modal-open');
        });
    })();
</script>
