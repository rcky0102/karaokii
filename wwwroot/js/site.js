document.addEventListener("DOMContentLoaded", function () {
    const toggle = document.getElementById("nav-toggle");
    const menu = document.getElementById("mobile-menu");

    if (!toggle || !menu) {
        return;
    }

    toggle.addEventListener("click", function () {
        const isOpen = !menu.classList.contains("hidden");
        menu.classList.toggle("hidden", isOpen);
        toggle.setAttribute("aria-expanded", String(!isOpen));
    });

    menu.querySelectorAll("a").forEach(function (link) {
        link.addEventListener("click", function () {
            menu.classList.add("hidden");
            toggle.setAttribute("aria-expanded", "false");
        });
    });
});
