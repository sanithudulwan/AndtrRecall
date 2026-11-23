// Small script used on every page: light / dark mode button and the mobile menu button.

// Show the correct icon on the theme buttons (moon in light mode, sun in dark mode)
function updateThemeIcons(theme) {
    document.querySelectorAll('.theme-toggle i').forEach(function (icon) {
        icon.className = theme === 'dark' ? 'bi bi-sun' : 'bi bi-moon-stars';
    });
}

// Change the theme, remember it in the browser, and tell the charts to redraw
function setTheme(theme) {
    document.documentElement.setAttribute('data-theme', theme);       // our own css
    document.documentElement.setAttribute('data-bs-theme', theme);    // Bootstrap
    localStorage.setItem('theme', theme);
    updateThemeIcons(theme);
    document.dispatchEvent(new CustomEvent('themechange'));
}

document.addEventListener('DOMContentLoaded', function () {
    updateThemeIcons(document.documentElement.getAttribute('data-theme'));

    document.querySelectorAll('.theme-toggle').forEach(function (button) {
        button.addEventListener('click', function () {
            var current = document.documentElement.getAttribute('data-theme');
            setTheme(current === 'dark' ? 'light' : 'dark');
        });
    });

    // Menu button for small screens
    var menuButton = document.getElementById('menuButton');
    var sidebar = document.getElementById('sidebar');
    if (menuButton && sidebar) {
        menuButton.addEventListener('click', function () {
            sidebar.classList.toggle('open');
        });
    }
});
