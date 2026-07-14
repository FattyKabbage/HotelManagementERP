(() => {
    const animateCounters = () => {
        document.querySelectorAll(".counter").forEach(counter => {
            const target = Number(counter.dataset.count || 0);
            if (!target) return;

            let count = 0;
            const speed = Math.max(1, target / 80);

            const update = () => {
                count += speed;
                if (count < target) {
                    counter.textContent = Math.ceil(count).toLocaleString();
                    requestAnimationFrame(update);
                    return;
                }

                counter.textContent = target.toLocaleString();
            };

            update();
        });
    };

    const setTodayDate = () => {
        const today = document.getElementById("todayDate");
        if (!today) return;

        today.textContent = new Date().toLocaleDateString("en-US", {
            weekday: "long",
            month: "long",
            day: "numeric",
            year: "numeric"
        });
    };

    const initDarkMode = () => {
        const dark = document.getElementById("darkMode");
        if (!dark) return;

        dark.addEventListener("click", () => {
            document.body.classList.toggle("dark-theme");
        });
    };

    // const initProfileMenu = () => {
    //     const profile = document.querySelector(".profile-dropdown");
    //     const menu = document.querySelector(".profile-menu");
    //     if (!profile || !menu) return;

    //     profile.addEventListener("click", e => {
    //         e.stopPropagation();
    //         menu.classList.toggle("show");
    //     });

    //     document.addEventListener("click", e => {
    //         if (!profile.contains(e.target) && !menu.contains(e.target)) menu.classList.remove("show");
    //     });
    // };

    const initPagedTables = (selector = ".js-paged-table") => {
        document.querySelectorAll(selector).forEach(table => {
            const rows = [...table.querySelectorAll("tbody tr[data-row]")];
            const pageSize = Number(table.dataset.pageSize || 8);
            const pager = table.closest(".dashboard-card, .hm-card, .rsv-card")?.querySelector("[data-dashboard-pager]");
            if (!pager || rows.length <= pageSize) return;

            let page = 1;
            const pages = Math.ceil(rows.length / pageSize);

            const render = () => {
                const start = (page - 1) * pageSize;
                const end = page * pageSize;

                rows.forEach((row, index) => {
                    row.classList.toggle("d-none", index < start || index >= end);
                });

                pager.innerHTML = `
                    <button type="button" class="btn btn-sm btn-outline-secondary" ${page === 1 ? "disabled" : ""} data-page="prev">Prev</button>
                    <span class="small text-muted">Page ${page} of ${pages}</span>
                    <button type="button" class="btn btn-sm btn-outline-secondary" ${page === pages ? "disabled" : ""} data-page="next">Next</button>`;
            };

            pager.addEventListener("click", e => {
                const target = e.target.closest("[data-page]");
                if (!target) return;

                page += target.dataset.page === "next" ? 1 : -1;
                page = Math.max(1, Math.min(page, pages));
                render();
            });

            render();
        });
    };

    const lineChart = (id, options) => {
        if (!window.Chart) return;

        const canvas = document.getElementById(id);
        if (!canvas) return;

        new Chart(canvas, {
            type: "line",
            data: {
                labels: options.labels || [],
                datasets: [{
                    label: options.label || "",
                    data: options.values || [],
                    fill: true,
                    tension: .35,
                    pointRadius: 2,
                    backgroundColor: options.backgroundColor || "rgba(13,110,253,.08)",
                    borderColor: options.borderColor || "rgba(13,110,253,.9)"
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: "index", intersect: false },
                plugins: { legend: { display: false } },
                scales: {
                    x: { grid: { display: false } },
                    y: { beginAtZero: true, max: options.max || undefined, ticks: { precision: 0 } }
                }
            }
        });
    };

    const doughnutChart = (id, options) => {
        if (!window.Chart) return;

        const canvas = document.getElementById(id);
        if (!canvas) return;

        new Chart(canvas, {
            type: "doughnut",
            data: {
                labels: options.labels || [],
                datasets: [{
                    data: options.values || [],
                    backgroundColor: options.colors || ["#4e73df", "#1cc88a", "#f6c23e", "#e74a3b", "#858796"]
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "62%",
                plugins: { legend: { position: "bottom" } }
            }
        });
    };

    window.DashboardUI = { initPagedTables, lineChart, doughnutChart };

    document.addEventListener("DOMContentLoaded", () => {
        animateCounters();
        setTodayDate();
        initDarkMode();
        // initProfileMenu();
        initPagedTables();
    });
})();