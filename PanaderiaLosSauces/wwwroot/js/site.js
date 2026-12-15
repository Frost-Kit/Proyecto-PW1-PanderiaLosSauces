// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


//**********************************************************************************************************************//
// ========== Para el boton del cambio de tema ==========

(function () {
    const btn = document.getElementById('themeToggleBtn');
    const icon = document.getElementById('themeIcon');
    const html = document.documentElement;

    function syncThemeUI() {
        const isDark = html.getAttribute('data-bs-theme') === 'dark';
        icon.className = isDark ? 'bi bi-sun-fill' : 'bi bi-moon-stars-fill';
        btn.setAttribute('aria-label', isDark ? 'Activar tema claro' : 'Activar tema oscuro');
    }

    syncThemeUI();

    // para la actualizacion del tema al cambiar pantalla
    window.addEventListener('storage', function (e) {
        if (e.key === 'bs-theme' && (e.newValue === 'dark' || e.newValue === 'light')) {
            html.setAttribute('data-bs-theme', e.newValue);
            syncThemeUI();
        }
    });

    btn.addEventListener('click', function () {
        const current = html.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light';
        const next = current === 'dark' ? 'light' : 'dark';
        html.setAttribute('data-bs-theme', next);
        try { localStorage.setItem('bs-theme', next); } catch (e) { }
        syncThemeUI();
    });
})();
//**********************************************************************************************************************//