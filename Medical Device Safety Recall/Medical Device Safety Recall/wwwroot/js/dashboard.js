
document.addEventListener("DOMContentLoaded", function () {
    const themeToggle = document.getElementById("themeToggle");
    const themeIcon = document.getElementById("themeIcon");
    const themeText = document.getElementById("themeText");

    if (!themeToggle) return;

    function applyTheme(theme) {
        document.documentElement.setAttribute("data-theme", theme);

        if (theme === "dark") {
            themeIcon.textContent = "☀️";
            themeText.textContent = "Light Mode";
            themeToggle.setAttribute("aria-label", "Switch to light mode");
        } else {
            themeIcon.textContent = "🌙";
            themeText.textContent = "Dark Mode";
            themeToggle.setAttribute("aria-label", "Switch to dark mode");
        }

        localStorage.setItem("customerPortalTheme", theme);
    }

    const savedTheme = localStorage.getItem("customerPortalTheme") || "light";
    applyTheme(savedTheme);

    themeToggle.addEventListener("click", function () {
        const currentTheme =
            document.documentElement.getAttribute("data-theme");

        applyTheme(currentTheme === "dark" ? "light" : "dark");
    });
});
