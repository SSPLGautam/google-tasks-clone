let currentListId = 0;

$(document).ready(function () {

    loadLists();

    // ADD LIST
    $("#addListBtn").click(function () {
        let name = $("#listName").val().trim();

        if (name === "") return;

        $.ajax({
            url: "/TaskList/AddList",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ name: name }),
            success: function () {
                $("#listName").val("");
                loadLists();
            }
        });
    });

});

function loadLists() {

    $.get("/TaskList/GetLists", function (data) {

        $("#listContainer").empty();

        if (data.length === 0) {
            $("#listTitle").text("No List");
            return;
        }

        data.forEach((l, index) => {

            // FIRST LIST AUTO SELECT
            if (index === 0 && currentListId === 0) {
                currentListId = l.id;
                $("#listTitle").text(l.name);

                if (typeof loadTasks === "function") {
                    loadTasks(); // 🔥 SAFE CALL
                }
            }

            $("#listContainer").append(`
                <li onclick="selectList(${l.id}, '${l.name}')">
                    ${l.name}
                </li>
            `);
        });

    });
}

// SELECT LIST
function selectList(id, name) {
    currentListId = id;
    $("#listTitle").text(name);

    if (typeof loadTasks === "function") {
        loadTasks(); // 🔥 SAFE CALL
    }
}