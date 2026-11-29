// Small script used by our layouts.
// Nimesh's dashboard.js changes the attribute  <html data-theme="light|dark">  when the theme button is clicked.
// Here we copy that value to Bootstrap (data-bs-theme) so Bootstrap forms and tables also change, and
// we tell the charts to redraw with the new colours.

function syncTheme() {
    var theme = document.documentElement.getAttribute('data-theme') || 'light';
    document.documentElement.setAttribute('data-bs-theme', theme);
    document.dispatchEvent(new CustomEvent('themechange'));
}

// Watch the data-theme attribute
new MutationObserver(syncTheme).observe(document.documentElement, { attributes: true, attributeFilter: ['data-theme'] });

document.addEventListener('DOMContentLoaded', function () {
    syncTheme();

    // Menu icon (☰) opens and closes the sidebar on small screens
    var menu = document.getElementById('menuButton');
    var sidebar = document.getElementById('sidebar');
    if (menu && sidebar) {
        menu.addEventListener('click', function () { sidebar.classList.toggle('open'); });
    }
});
