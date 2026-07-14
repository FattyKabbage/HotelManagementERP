document.addEventListener("DOMContentLoaded", function () {

    // ==========================
    // FILTERS
    // ==========================

    const search =
        document.getElementById("roomSearch");

    const filter =
        document.getElementById("statusFilter");

    const toggle =
        document.getElementById("viewToggle");

    const clearButton =
        document.getElementById("clearFilters");

    function filterCards() {

        const keyword =
            search?.value.toLowerCase() || "";

        const status =
            filter?.value.toLowerCase() || "";

        document
            .querySelectorAll(".room-card")
            .forEach(card => {

                const text =
                    card.innerText.toLowerCase();

                const visible =
                    text.includes(keyword)
                    &&
                    (
                        status === ""
                        ||
                        text.includes(status)
                    );

                card.style.display =
                    visible
                        ? "block"
                        : "none";

            });

    }

    search?.addEventListener(
        "keyup",
        filterCards);

    filter?.addEventListener(
        "change",
        filterCards);

    clearButton?.addEventListener(
        "click",
        function () {

            search.value = "";

            filter.value = "";

            toggle.value = "card";

            document
                .getElementById("cardView")
                .style.display = "block";

            document
                .getElementById("tableView")
                .style.display = "none";

            filterCards();

        });

    toggle?.addEventListener(
        "change",
        function () {

            if (toggle.value === "card") {

                document
                    .getElementById("cardView")
                    .style.display = "block";

                document
                    .getElementById("tableView")
                    .style.display = "none";

            }
            else {

                document
                    .getElementById("cardView")
                    .style.display = "none";

                document
                    .getElementById("tableView")
                    .style.display = "block";

            }

        });

    // ==========================
    // ROOM DETAILS MODAL
    // ==========================

    const modalElement =
        document.getElementById("roomModal");

    if (!modalElement)
        return;

    const modal =
        new bootstrap.Modal(
            modalElement);

    document
        .querySelectorAll(".room-card")
        .forEach(card => {

            card.addEventListener(
                "click",
                function () {

                    const roomId =
                        this.dataset.roomId;

                    fetch(
                        `/Room/GetRoomDetails?id=${roomId}`
                    )
                        .then(response =>
                            response.json())
                        .then(room => {

                            document
                                .getElementById("roomImage")
                                .src =
                                room.imagePath ||
                                "/images/default-room.jpg";

                            document
                                .getElementById("roomNumber")
                                .innerText =
                                room.roomNumber;

                            document
                                .getElementById("roomType")
                                .innerText =
                                room.roomType;

                            document
                                .getElementById("roomFloor")
                                .innerText =
                                room.floor;

                            document
                                .getElementById("roomCapacity")
                                .innerText =
                                room.capacity;

                            document
                                .getElementById("roomPrice")
                                .innerText =
                                room.price;

                            document
                                .getElementById("roomStatus")
                                .innerText =
                                room.status;

                            document
                                .getElementById("roomDescription")
                                .innerText =
                                room.description || "";

                            const editButton =
                                document.getElementById("editRoomButton");

                            if (editButton) {

                                editButton.href =
                                    `/Room/Edit?id=${roomId}`;

                            }

                            modal.show();

                        });

                });

        });

});