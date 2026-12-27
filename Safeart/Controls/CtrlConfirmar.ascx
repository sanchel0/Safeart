<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlConfirmar.ascx.cs" Inherits="Safeart.CtrlConfirmar" %>

<style>
    .sa-confirm-fondo { display:none; position:fixed; inset:0; background:rgba(0,0,0,.55); z-index:2000; align-items:center; justify-content:center; padding:16px; }
    .sa-confirm-fondo.abierto { display:flex; }
    .sa-confirm-caja { background:var(--color-bg-surface); max-width:420px; width:100%; border-radius:var(--radius-md); padding:24px; text-align:center; }
    .sa-confirm-acciones { display:flex; gap:10px; justify-content:center; margin-top:20px; }
</style>

<div id="saConfirmFondo" class="sa-confirm-fondo" role="dialog" aria-modal="true">
    <div class="sa-confirm-caja">
        <h3 id="saConfirmTitulo" style="margin:0 0 10px 0;"><%= Titulo %></h3>
        <p id="saConfirmMensaje" style="color:var(--color-text-muted); font-size:14px;"></p>
        <div class="sa-confirm-acciones">
            <button type="button" id="saConfirmCancelar" class="sa-btn-secondary" style="width:auto; padding:10px 20px;"><%= TextoCancelar %></button>
            <button type="button" id="saConfirmAceptar" class="sa-btn-primary" style="width:auto; padding:10px 20px;"><%= TextoAceptar %></button>
        </div>
    </div>
</div>

<script type="text/javascript">
    (function () {
        var fondo = document.getElementById('saConfirmFondo');
        var msg = document.getElementById('saConfirmMensaje');
        var pendiente = null;

        function cerrar() { fondo.classList.remove('abierto'); pendiente = null; }

        // Se llama desde OnClientClick="return saConfirmar(this, '...');"
        window.saConfirmar = function (boton, mensaje) {
            if (boton.getAttribute('data-confirmado') === '1') {
                boton.removeAttribute('data-confirmado');
                return true;                       // segunda pasada: deja seguir el postback
            }
            msg.textContent = mensaje;
            pendiente = boton;
            fondo.classList.add('abierto');
            return false;                          // primera pasada: frena el postback
        };

        document.getElementById('saConfirmCancelar').onclick = cerrar;
        fondo.onclick = function (e) { if (e.target === fondo) cerrar(); };

        document.getElementById('saConfirmAceptar').onclick = function () {
            var b = pendiente;
            cerrar();
            if (b) { b.setAttribute('data-confirmado', '1'); b.click(); }   // reejecuta el click original
        };
    })();
</script>