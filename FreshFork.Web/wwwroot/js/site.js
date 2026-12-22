// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const adminPassword = document.getElementById("adminPassword");
const toggleAdminPassword = document.getElementById("toggleAdminPassword");

if (adminPassword && toggleAdminPassword) {
    const icon = toggleAdminPassword.querySelector("i");

    toggleAdminPassword.addEventListener("click", () => {
        const showingPassword = adminPassword.type === "text";
        adminPassword.type = showingPassword ? "password" : "text";
        toggleAdminPassword.setAttribute("aria-label", showingPassword ? "Show password" : "Hide password");
        toggleAdminPassword.setAttribute("aria-pressed", String(!showingPassword));
        icon.classList.toggle("bi-eye", showingPassword);
        icon.classList.toggle("bi-eye-slash", !showingPassword);
        adminPassword.focus();
    });
}
