
document.addEventListener("DOMContentLoaded", function () {

    const notification = document.querySelector(".notification-count");

    if (notification) {

        notification.innerHTML = "3";

        setInterval(function () {

            notification.classList.toggle("pulse");

        }, 1200);

    }

    const links = document.querySelectorAll("a");

    links.forEach(function (link) {

        link.addEventListener("click", function () {

            links.forEach(function (x) {

                x.classList.remove("active-link");

            });

            this.classList.add("active-link");

        });

    });

    const tooltips = document.querySelectorAll("[data-tooltip]");

    tooltips.forEach(function (item) {
        item.addEventListener("mouseenter", function () {
            item.setAttribute("title", item.dataset.tooltip);
        });

    });

    window.addEventListener("resize", function () {

        const sidebar = document.querySelector(".sidebar");

        const overlay = document.querySelector(".sidebar-overlay");

        if (window.innerWidth > 992) {

            if (sidebar) {

                sidebar.classList.remove("show");

            }

            if (overlay) {

                overlay.classList.remove("show");

            }

        }

    });

});
