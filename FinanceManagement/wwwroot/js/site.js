// Клиентский JavaScript для поведения интерфейса в браузере.
// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Переключение оформления. Выбор хранится в localStorage и применяется на всех страницах.
(() => {
    const button = document.getElementById("theme-toggle");
    const storageKey = "finance-management.theme";
    if (!button) return;

    const label = button.querySelector(".theme-toggle-label");
    const icon = button.querySelector(".theme-toggle-icon");

    const applyTheme = (isDark) => {
        document.body.dataset.theme = isDark ? "dark" : "light";
        button.setAttribute("aria-pressed", String(isDark));
        button.setAttribute(
            "aria-label",
            isDark ? "Включить светлую тему" : "Включить тёмную тему");
        if (label) label.textContent = isDark ? "Светлая тема" : "Тёмная тема";
        if (icon) icon.textContent = isDark ? "☀" : "☾";
    };

    let isDark = false;
    try {
        isDark = localStorage.getItem(storageKey) === "dark";
    } catch {
        // Если браузер запрещает локальное хранилище, кнопка всё равно работает до перезагрузки.
    }
    applyTheme(isDark);

    button.addEventListener("click", () => {
        isDark = document.body.dataset.theme !== "dark";
        applyTheme(isDark);
        try {
            localStorage.setItem(storageKey, isDark ? "dark" : "light");
        } catch {
            // Тема останется включённой до перехода на другую страницу.
        }
    });
})();
