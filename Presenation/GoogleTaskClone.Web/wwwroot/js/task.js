let currentListId = null;
let selectedListIds = [];

$(document).ready(function () {

    loadTaskLists();

    $(document).on('click', '.list-name', function () {
        const id = $(this).data('id');
        currentListId = id;

        $('.list-checkbox').prop('checked', false);
        selectedListIds = [];

        loadTasks(id);
    });

    $('#btnAddTaskList').click(function () {
        $('#listName').val('');
        $('#taskListModal').modal('show');
    });
    //Create a new list function
    $('#saveTaskList').click(function () {

        const name = $('#listName').val();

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
                loadTaskLists();
            }
        });
    });

    $('#btnAddTask').click(function () {
        //console.log("CurrentListId:", currentListId); 
        //if (!currentListId) return alert("Select list first");
        loadListsInModal();
        $('#taskModal').modal('show');
    });
    //Create Task function
    $('#saveTask').click(function () {

        const token = $('input[name="__RequestVerificationToken"]').val();

        const selectedListId = $('#taskListDropdownModal').val();

        if (!selectedListId) {
            alert("Please select a list");
            return;
        }

        $.ajax({
            url: '/Task/Create',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                title: $('#taskTitle').val(),
                description: $('#taskDescription').val(),
                dueDate: $('#taskDueDate').val(),
                taskListId: parseInt(selectedListId)
            }),
            headers: { 'RequestVerificationToken': token },
            success: function () {

                $('#taskModal').modal('hide');


                loadTasks(selectedListId);
            }
        });
    });


    //list cheackbox After cheack loadd all tak related to the these list
    $(document).on('change', '.list-checkbox', function () {

        const id = parseInt($(this).data('id'));

        if ($(this).is(':checked')) {
            selectedListIds.push(id);
        } else {
            selectedListIds = selectedListIds.filter(x => x !== id);
        }

        currentListId = null;

        if (selectedListIds.length > 0) {
            loadMultipleTasks();
        }
    });
    //task toggle complete function
    $(document).on('change', '.task-checkbox', function () {

        const id = $(this).data('task-id');

        $.post(`/Task/ToggleComplete/${id}`, function () {
            reloadTasks();
        });
    });
    //star task function
    $(document).on('click', '.star-task', function () {

        const id = $(this).data('task-id');

        $.post(`/Task/ToggleStar/${id}`, function () {
            reloadTasks();
        });
    });


    //Delete task 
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

});
//Load list inside modal
function loadListsInModal() {

    $.get('/TaskList/GetAll', function (res) {

        if (res.success) {

            let html = '<option value="">-- Select List --</option>';

            res.data.forEach(list => {
                html += `<option value="${list.id}">${list.name}</option>`;
            });

            $('#taskListDropdownModal').html(html);
        }
    });
}
//load all task list function
function loadTaskLists() {
    $("#taskListsContainer").load('/TaskList/GetAllPartial');
}
//load task by specfic list Id
function loadTasks(listId) {
    $("#tasksContainer").load(`/Task/GetTasksPartial?listId=${listId}`);
}
//Load Task when we choose multiple list 
function loadMultipleTasks() {
    $.ajax({
        url: '/Task/GetTasksByMultipleLists',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(selectedListIds),
        success: function (res) {

            let html = '';

            res.data.forEach(group => {

                html += `<h5>${group.listName}</h5>`;

                group.tasks.forEach(task => {
                    html += `
                        <div class="task-card p-2 mb-2 border">
                            ${task.title}
                        </div>
                    `;
                });
            });

            $('#tasksContainer').html(html);
        }
    });
}

function reloadTasks() {
    if (currentListId) {
        loadTasks(currentListId);
    } else {
        loadMultipleTasks();
    }
}