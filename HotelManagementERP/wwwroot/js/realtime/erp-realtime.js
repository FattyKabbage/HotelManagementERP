(function () {
    if (!window.signalR) {
        console.warn("[SOJOURN Realtime] SignalR client library is not loaded.");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/erpHub")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    let refreshTimer = null;
    let refreshLocked = false;

    const pageRules = {
        DashboardRefresh: ["dashboard", "audittrail"],
        ReservationStatusUpdated: ["dashboard", "reservation", "audittrail"],
        RoomStatusUpdated: ["dashboard", "room", "housekeeping", "reservation", "checkin", "checkout", "audittrail"],
        RoomTypeUpdated: ["dashboard", "room", "roomtype", "reservation", "checkin", "checkout", "audittrail"],
        CheckInStatusUpdated: ["dashboard", "checkin", "checkout", "room", "reservation", "audittrail"],
        CheckoutStatusUpdated: ["dashboard", "checkout", "billing", "housekeeping", "checkin", "audittrail"],
        HousekeepingTaskUpdated: ["dashboard", "housekeeping", "checkout", "audittrail"],
        BillingStatusUpdated: ["dashboard", "billing", "checkout", "audittrail"],
        PaymentStatusUpdated: ["dashboard", "reservation", "billing", "payment", "audittrail"],
        HotelSettingsUpdated: ["dashboard", "billing", "reservation", "checkin", "checkout", "hotelsettings", "settings", "audittrail"]
    };
   

    function getCurrentArea() {
        const path = window.location.pathname.toLowerCase();

        if (path === "/" || path.includes("/dashboard")) return "dashboard";
        if (path.includes("/reservation")) return "reservation";
        if (path.includes("/roomtype")) return "roomtype";
        if (path.includes("/room")) return "room";
        if (path.includes("/checkout")) return "checkout";
        if (path.includes("/checkin")) return "checkin";
        if (path.includes("/billing")) return "billing";
        if (path.includes("/housekeeping")) return "housekeeping";
        if (path.includes("/hotelsettings")) return "hotelsettings";
        if (path.includes("/settings")) return "settings";
        if (path.includes("/guest")) return "guest";
        if (path.includes("/report")) return "report";
        if (path.includes("/payment")) return "payment";
        if (path.includes("/audittrail")) return "audittrail";

        return "unknown";
    }

    function shouldRefresh(eventName) {
        const currentArea = getCurrentArea();
        const affectedAreas = pageRules[eventName] || [];

        return affectedAreas.includes(currentArea);
    }

    function createRefreshIndicator() {
        let indicator = document.getElementById("sojournRealtimeIndicator");

        if (indicator) return indicator;

        indicator = document.createElement("div");
        indicator.id = "sojournRealtimeIndicator";
        indicator.innerHTML = '<i class="bi bi-arrow-repeat"></i><span>Updating realtime data...</span>';

        indicator.style.position = "fixed";
        indicator.style.right = "22px";
        indicator.style.bottom = "22px";
        indicator.style.zIndex = "99999";
        indicator.style.display = "none";
        indicator.style.alignItems = "center";
        indicator.style.gap = "8px";
        indicator.style.background = "#4E4038";
        indicator.style.color = "#fff";
        indicator.style.borderRadius = "999px";
        indicator.style.padding = "11px 16px";
        indicator.style.fontSize = "12px";
        indicator.style.fontWeight = "800";
        indicator.style.boxShadow = "0 12px 28px rgba(0,0,0,.18)";

        document.body.appendChild(indicator);

        return indicator;
    }

    function showRefreshIndicator() {
        const indicator = createRefreshIndicator();
        indicator.style.display = "flex";
    }

    function scheduleRefresh(eventName, payload) {
        if (!shouldRefresh(eventName)) {
            console.info("[SOJOURN Realtime] Event received but page not affected:", eventName, payload);
            return;
        }

        if (refreshLocked || refreshTimer) return;

        refreshLocked = true;

        console.info("[SOJOURN Realtime] Page refresh scheduled:", eventName, payload);

        if (document.hidden) {
            sessionStorage.setItem("sojournPendingRealtimeRefresh", "true");
            return;
        }

        showRefreshIndicator();

        refreshTimer = setTimeout(function () {
            window.location.reload();
        }, 900);
    }

    function bindRefreshEvent(eventName) {
        connection.on(eventName, function (payload) {
            scheduleRefresh(eventName, payload);
        });
    }

    Object.keys(pageRules).forEach(bindRefreshEvent);

    connection.onreconnecting(function () {
        console.warn("[SOJOURN Realtime] Reconnecting...");
    });

    connection.onreconnected(function () {
        console.info("[SOJOURN Realtime] Reconnected.");
    });

    connection.onclose(function () {
        console.warn("[SOJOURN Realtime] Connection closed.");
    });

    async function startRealtime() {
        try {
            await connection.start();

            console.info("[SOJOURN Realtime] Connected.");

            await connection.invoke("Ping");
        }
        catch (error) {
            console.error("[SOJOURN Realtime] Connection failed:", error);

            setTimeout(startRealtime, 5000);
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        startRealtime();

        if (sessionStorage.getItem("sojournPendingRealtimeRefresh") === "true") {
            sessionStorage.removeItem("sojournPendingRealtimeRefresh");
            showRefreshIndicator();

            setTimeout(function () {
                window.location.reload();
            }, 700);
        }
    });

    document.addEventListener("visibilitychange", function () {
        if (!document.hidden && sessionStorage.getItem("sojournPendingRealtimeRefresh") === "true") {
            sessionStorage.removeItem("sojournPendingRealtimeRefresh");
            showRefreshIndicator();

            setTimeout(function () {
                window.location.reload();
            }, 700);
        }
    });

    window.sojournRealtime = connection;
})();