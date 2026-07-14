document.addEventListener("DOMContentLoaded", function () {
    const toggle = document.querySelector(".sidebar-toggle");
    const sidebar = document.querySelector(".sidebar");
    const overlay = document.querySelector(".sidebar-overlay");
    const links = document.querySelectorAll(".sidebar-menu a");

    if (!toggle || !sidebar || !overlay) return;

    function isMobile() {
        return window.innerWidth <= 992;
    }

    function openSidebar() {
        sidebar.classList.add("show");
        overlay.classList.add("show");
        document.body.classList.add("sidebar-open");
        toggle.setAttribute("aria-expanded", "true");
    }

    function closeSidebar() {
        sidebar.classList.remove("show");
        overlay.classList.remove("show");
        document.body.classList.remove("sidebar-open");
        toggle.setAttribute("aria-expanded", "false");
    }

    function syncSidebar() {
        if (!isMobile()) closeSidebar();
    }

    toggle.addEventListener("click", function (e) {
        e.preventDefault();
        e.stopPropagation();

        if (sidebar.classList.contains("show")) closeSidebar();
        else openSidebar();
    });

    overlay.addEventListener("click", closeSidebar);

    links.forEach(function (link) {
        link.addEventListener("click", function () {
            links.forEach(x => x.classList.remove("active"));
            this.classList.add("active");

            if (isMobile()) closeSidebar();
        });
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") closeSidebar();
    });

    window.addEventListener("resize", syncSidebar);

    syncSidebar();
});