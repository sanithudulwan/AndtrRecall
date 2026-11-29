document.addEventListener("DOMContentLoaded", function () {
    const root = document.documentElement;
    const toggle = document.getElementById("themeToggle");
    const icon = document.getElementById("themeIcon");
    const label = document.getElementById("themeText");

    function applyTheme(theme) {
        const value = theme === "dark" ? "dark" : "light";
        root.setAttribute("data-theme", value);
        root.setAttribute("data-bs-theme", value);
        if (icon) icon.textContent = value === "dark" ? "☀️" : "🌙";
        if (label) label.textContent = value === "dark" ? "Light Mode" : "Dark Mode";
        if (toggle) toggle.setAttribute("aria-label", value === "dark" ? "Switch to light mode" : "Switch to dark mode");
        try { localStorage.setItem("customerPortalTheme", value); } catch (_) { /* storage may be disabled */ }
        document.dispatchEvent(new CustomEvent("themechange", { detail: { theme: value } }));
    }

    let saved = "light";
    try { saved = localStorage.getItem("customerPortalTheme") || "light"; } catch (_) {}
    applyTheme(saved);
    if (toggle) toggle.addEventListener("click", function () {
        applyTheme(root.getAttribute("data-theme") === "dark" ? "light" : "dark");
    });
});