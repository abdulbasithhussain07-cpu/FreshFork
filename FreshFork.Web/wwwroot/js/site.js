// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.querySelectorAll("[data-toggle-password]").forEach((toggle) => {
    const password = document.getElementById(toggle.dataset.togglePassword);
    const icon = toggle.querySelector("i");

    if (!password || !icon) return;

    toggle.addEventListener("click", () => {
        const showingPassword = password.type === "text";
        password.type = showingPassword ? "password" : "text";
        toggle.setAttribute("aria-label", showingPassword ? "Show password" : "Hide password");
        toggle.setAttribute("aria-pressed", String(!showingPassword));
        icon.classList.toggle("bi-eye", showingPassword);
        icon.classList.toggle("bi-eye-slash", !showingPassword);
        password.focus();
    });
});
