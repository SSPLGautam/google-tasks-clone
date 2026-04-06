let currentListId = null;
let selectedListIds = [];
let isStarredView = false;

$(document).ready(function () {

    $(document).on("click", ".all-task", function () {
        resetState("All Tasks");
        $("#tasksContainer").load("/Task/GetAllTasksGrouped");
    });

    $(document).on("click", ".starred-filter", function () {
        isStarredView = true;
        currentListId = null;
        selectedListIds = [];

        $("#selectedListTitle").text("Starred Tasks");
        $("#tasksContainer").load("/Task/GetStarredTasks");
    });


    $(document).on('change', '.list-checkbox', function ()
    {
        if (isStarredView)
            return;

            
        const id = parseInt($(this).data('id'));

        if ($(this).is(':checked')) {
            if (!selectedListIds.includes(id)) {
                selectedListIds.push(id);
            }
        } else {
            selectedListIds = selectedListIds.filter(x => x !== id);
        }

        currentListId = null;
        isStarredView = false;

        if (selectedListIds.length > 0) {
            loadMultipleTasks();
        }
    });


    $('#btnAddTaskList').click(function () {
        $('#listName').val('');
        $('#taskListModal').modal('show');
    });

    $('#saveTaskList').click(function () {

        const name = $('#listName').val().trim();
        if (!name) return alert("Enter name");

        const token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/TaskList/Create',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ name: name }),
            headers: { 'RequestVerificationToken': token },
            success: function () {
                $('#taskListModal').modal('hide');
            }
        });
    });


    $(document).on("click", ".edit-list", function () {

        $("#renameListId").val($(this).data("id"));
        $("#renameListName").val($(this).data("name"));

        $("#renameListModal").modal("show");
    });

    $("#saveRenameBtn").click(function () {

        let id = $("#renameListId").val();
        let name = $("#renameListName").val().trim();

        if (!name) return alert("Name required");

        $.ajax({
            url: "/TaskList/Update",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ id: id, name: name }),
            success: function (res) {

                if (res.success) {
                    $("#renameListModal").modal("hide");
                } else {
                    alert(res.message);
                }
            }
        });
    });


    $(document).on("click", ".delete-list", function () {

        let id = $(this).data("id");

        if (!confirm("Delete this list?")) return;

        $.ajax({
            url: "/TaskList/Delete?id=" + id,
            type: "DELETE",
            success: function (res) {
                if (res.success) {
                    $("#tasksContainer").html('');
                }
            }
        });
    });


    $('#btnAddTask').click(function () {
        loadListsInModal();
        $('#taskModal').modal('show');
    });

    $('#saveTask').click(function () {

        const token = $('input[name="__RequestVerificationToken"]').val();
        const listId = $('#taskListDropdownModal').val();

        if (!listId) return alert("Select list");

        $.ajax({
            url: '/Task/Create',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                title: $('#taskTitle').val(),
                description: $('#taskDescription').val(),
                dueDate: $('#taskDueDate').val(),
                taskListId: parseInt(listId)
            }),
            headers: { 'RequestVerificationToken': token },
            success: function () {
                $('#taskModal').modal('hide');
                reloadTasks();
            }
        });
    });


    $(document).on('click', '.delete-task', function () {

        const id = $(this).data('task-id');

        $.ajax({
            url: `/Task/Delete/${id}`,
            type: 'DELETE',
            success: function () {
                reloadTasks();
            }
        });
    });


    $(document).on('change', '.task-checkbox', function () {

        const id = $(this).data('task-id');

        $.post(`/Task/ToggleComplete/${id}`, function () {
            reloadTasks();
        });
    });


    $(document).on('click', '.star-task', function () {

        const id = $(this).data('task-id');
        const card = $(this).closest('.task-card');

        $.post(`/Task/ToggleStar/${id}`, function () {

            if (isStarredView) {
                card.fadeOut(300, function () {
                    $(this).remove();
                });
            } else {
                reloadTasks();
            }
        });
    });

});



function resetState(title) {
    currentListId = null;
    selectedListIds = [];
    isStarredView = false;
    $("#selectedListTitle").text(title);
}

function loadTasks(listId) {
    $("#tasksContainer").load(`/Task/GetTasksPartial?listId=${listId}`);
}

function loadMultipleTasks() {
    $.ajax({
        url: '/Task/GetTasksByMultipleLists',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(selectedListIds),
        success: function (html) {
            $('#tasksContainer').html(html);
        }
    });
}

function reloadTasks() {

    if (isStarredView) {
        $("#tasksContainer").load("/Task/GetStarredTasks");
    }
    else if (currentListId) {
        loadTasks(currentListId);
    }
    else if (selectedListIds.length > 0) {
        loadMultipleTasks();
    }
    else {
        $("#tasksContainer").load("/Task/GetAllTasksGrouped");
    }
}

function loadListsInModal() {

    $.get('/TaskList/GetAll', function (res) {

        if (res.success) {

            let html = '<option value="">Select List</option>';

            res.data.forEach(list => {
                html += `<option value="${list.id}">${list.name}</option>`;
            });

            $('#taskListDropdownModal').html(html);
        }
    });
}

function getStarredTasks() {

    $.get('/Task/GetStarredTasks', function (res) {

        if (res) {
            $('#tasksContainer').html(res);
        }
    });
   
}