let currentListId = null;
let selectedListIds = [];
let isStarredView = false;

$(document).ready(function () {

    //  ALL TASKS
    $(document).on("click", ".all-task", function () {
        resetState("All Tasks");
        $("#tasksContainer").load("/Task/GetAllTasksGrouped", function () {
            initializeDragDrop();
        });
    });

 // SUBTASK ADD 
    $(document).on("keydown", ".subtask-input", function (e) {

        if (e.key === "Enter") {

            e.preventDefault(); 

            let input = $(this);
            let title = input.val().trim();

            if (!title) return;

            let parentId = input.data("parent-id");
            let listId = input.data("list-id");

            console.log("Subtask:", title, parentId, listId);

            $.ajax({
                url: "/Task/CreateSubTask",
                type: "POST",
                contentType: "application/json",
                data: JSON.stringify({
                    title: title,
                    parentTaskId: parentId,
                    taskListId: listId
                }),
                success: function () {
                    input.val("");
                    reloadTasks();
                },
                error: function (err) {
                    console.log("ERROR:", err);
                }
            });
        }
    });
    //  STARRED
    $(document).on("click", ".starred-filter", function () {
        isStarredView = true;
        currentListId = null;
        selectedListIds = [];

        $("#selectedListTitle").text("Starred Tasks");
        $("#tasksContainer").load("/Task/GetStarredTasks");
    });

    //  MULTIPLE LIST SELECT
    $(document).on('change', '.list-checkbox', function () {

        if (isStarredView) return;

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

        loadMultipleTasks();
    });
    //  CREATE LIST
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
                reloadTaskLists();
            }
        });
    });
    //  RENAME LIST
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
                    reloadTaskLists();
                } else {
                    alert(res.message);
                }
            }
        });
    });
    //  DELETE LIST
    $(document).on("click", ".delete-list", function () {

        let id = $(this).data("id");

        if (!confirm("Delete this list?")) return;

        $.ajax({
            url: "/TaskList/Delete?id=" + id,
            type: "DELETE",
            success: function (res) {

                if (res.success) { 

                    reloadTaskLists();
                    if (currentListId == id) {
                        resetState("All Tasks");
                    }
                    selectedListIds = selectedListIds.filter(x => x !== id);

                    reloadTasks();
                }
            }
        });
    });
    //  ADD TASK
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
                reloadTaskLists() 
            }
        });
    });  
    //  DELETE TASK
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
    //  TOGGLE COMPLETE
    $(document).on('change', '.task-checkbox', function () {

        const id = $(this).data('task-id');  

        $.post(`/Task/ToggleComplete/${id}`, function () {
            reloadTasks();
        });
    });     
    //  TOGGLE STAR
    $(document).on('click', '.star-task', function () {

        const id = $(this).data('task-id');
        const card = $(this).closest('.task-item');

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
function initializeDragDrop() {

    console.log("Drag init called");

 
    $(".task-items").each(function () {
        if ($(this).hasClass("ui-sortable")) {
            $(this).sortable("destroy");
        }
    });

    $(".task-items").sortable({
        connectWith: ".task-items",

        items: "> .gtask-item",
        cancel: ".subtask-input, .subtask-item",
        placeholder: "task-placeholder",

        cursor: "move",
        tolerance: "pointer",         
        distance: 5,

        start: function (e, ui) {
            ui.helper.css("width", ui.item.width());
        },

        receive: function (event, ui) {

            const taskId = ui.item.data("task-id");
            const newListId = $(this).data("list-id");

        

            if (!taskId || !newListId) {
               
                return;
            }

            moveTask(taskId, newListId);
        },

        update: function (event, ui) {

            if (this === ui.item.parent()[0]) {

                let orderedIds = [];

                $(this).children(".gtask-item").each(function () {
                    orderedIds.push($(this).data("task-id"));
                });

                updateOrder(orderedIds);
            }
        }
    }).disableSelection();
}
function resetState(title) {
    currentListId = null;
    selectedListIds = [];
    isStarredView = false;
    $("#selectedListTitle").text(title);  
}         

function loadTasks(listId) {
    $("#tasksContainer").load(`/Task/GetTasksPartial?listId=${listId}`, function () {
        initializeDragDrop();
    });
}

//Load list

function reloadTaskLists() {
    $("#taskListsContainer").load("/TaskList/GetAllPartial");
}

function loadMultipleTasks() {
    $.ajax({
        url: '/Task/GetTasksByMultipleLists',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(selectedListIds),
        success: function (html) {
            $('#tasksContainer').html(html);
            initializeDragDrop();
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
        $("#tasksContainer").load("/Task/GetAllTasksGrouped", function () {
            initializeDragDrop();
        });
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
