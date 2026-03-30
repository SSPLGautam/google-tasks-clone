
let currentListId = null;
let currentListName = '';

$(document).ready(function () {
    

    const token = $('input[name="__RequestVerificationToken"]').val();
   


    initializeEventHandlers();

   
    loadTaskLists();

    setTimeout(function () {
        if (currentListId === null) {
          
            selectTaskList(1, 'My Tasks');
        }
    }, 500);
});   

function initializeEventHandlers() {


    $('#btnAddTaskList').off('click').on('click', function () {
        console.log('Add task list button clicked');
        $('#taskListModalTitle').text('Create Task List');
        $('#listId').val('');
        $('#listName').val('');
        $('#taskListModal').modal('show');
    });


    $('#saveTaskList').off('click').on('click', function () {
        const name = $('#listName').val().trim();
        console.log('Saving task list:', name);

        if (!name) {
            alert('Please enter a list name');
            return;
        }

        const data = {
            Name: name,
            TaskCount: 0
        };

        const token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/TaskList/Create',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: {
                'RequestVerificationToken': token
            },
            success: function (response) {
              
                if (response.success) {
                    $('#taskListModal').modal('hide');
                    loadTaskLists();
                    alert(response.message);
                } else {
                    alert('Error: ' + response.message);
                }
            },
            error: function ( error) {
              
                alert('Error saving task list. Please try again.');
            }
        });
    });

    // Delete Task List (using event delegation)
    $(document).off('click', '.delete-list').on('click', '.delete-list', function (e) {
        e.stopPropagation();
        const id = $(this).data('id');
        const name = $(this).data('name');
      

        $('#deleteMessage').text(`Are you sure you want to delete "${name}"? All tasks in this list will also be deleted.`);
        $('#deleteId').val(id);
        $('#deleteType').val('tasklist');
        $('#deleteModal').modal('show');
    });

    

    // Add Task button
    $('#btnAddTask').off('click').on('click', function () {
       

        if (!currentListId) {
            alert('Please select a task list first');
            return;
        }

        // Reset form
        $('#taskModalTitle').text('Add Task');
        $('#taskId').val('');
        $('#taskTitle').val('');
        $('#taskDescription').val('');
        $('#taskDueDate').val('');

        // Open modal
        $('#taskModal').modal('show');
    });
               
    // Save Task
    $('#saveTask').off('click').on('click', function () {
       

        if (!currentListId) {
            alert('No task list selected. Please select a list first.');
            return;
        }

        const taskId = $('#taskId').val();
        const title = $('#taskTitle').val().trim();
        const description = $('#taskDescription').val();
        const dueDate = $('#taskDueDate').val();

        if (!title) {
            alert('Please enter a task title');
            return;
        }

 
        const taskData = {
            Id: taskId ? parseInt(taskId) : 0,
            Title: title,
            Description: description || "",
            DueDate: dueDate || null,
            TaskListId: currentListId,  
            IsCompleted: false,
            IsStarred: false
        };

        

        const token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/Task/Create',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(taskData),
            headers: {
                'RequestVerificationToken': token
            },
            success: function (response) {
                console.log('Save task response:', response);
                if (response.success) {
                    $('#taskModal').modal('hide');
                
                    if (currentListId) {
                        loadTasks(currentListId);
                    }
                    alert('Task created successfully!');
                } else {
                    alert('Error: ' + response.message);
                }
            },
            error: function (xhr, status, error) {
                console.error('Save Task Error:', xhr);
                console.error('Status:', xhr.status);
                console.error('Response:', xhr.responseText);
                alert('Error saving task. Status: ' + xhr.status);
            }
        });
    });


    $(document).off('change', '.task-checkbox').on('change', '.task-checkbox', function () {
        const taskId = $(this).data('task-id');
        console.log('Toggling task complete:', taskId);

        const token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: `/Task/ToggleComplete/${taskId}`,
            type: 'POST',
            headers: {
                'RequestVerificationToken': token
            },
            success: function (response) {
                console.log('Toggle complete response:', response);
                if (response.success) {
                    if (currentListId) {
                        loadTasks(currentListId);
                    }
                } else {
                    alert(response.message);
                }
            },
            error: function (xhr, status, error) {
                console.error('Toggle Error:', xhr);
                alert('Error updating task status');
            }
        });
    });


    $(document).off('click', '.star-icon').on('click', '.star-icon', function () {
        const taskId = $(this).data('task-id');
        console.log('Toggling star:', taskId);

        const token = $('input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: `/Task/ToggleStar/${taskId}`,
            type: 'POST',
            headers: {
                'RequestVerificationToken': token
            },
            success: function (response) {
                console.log('Toggle star response:', response);
                if (response.success) {
                    if (currentListId) {
                        loadTasks(currentListId);
                    }
                } else {
                    alert(response.message);
                }
            },
            error: function (xhr, status, error) {
                console.error('Star Error:', xhr);
                alert('Error updating star status');
            }
        });
    });

 
    $(document).off('click', '.edit-task').on('click', '.edit-task', function () {
        const taskId = $(this).data('task-id');
        console.log('Editing task:', taskId);

        $.ajax({
            url: `/Task/GetTask/${taskId}`,
            type: 'GET',
            success: function (response) {
                console.log('Get task response:', response);
                if (response.success) {
                    const task = response.data;
                    $('#taskModalTitle').text('Edit Task');
                    $('#taskId').val(task.id);
                    $('#taskTitle').val(task.title);
                    $('#taskDescription').val(task.description);
                    if (task.dueDate) {
                        $('#taskDueDate').val(task.dueDate.split('T')[0]);
                    } else {
                        $('#taskDueDate').val('');
                    }
                    $('#taskModal').modal('show');
                } else {
                    alert(response.message);
                }
            },
            error: function (xhr, status, error) {
                console.error('Edit Error:', xhr);
                alert('Error loading task');
            }
        });
    });

 
    $(document).off('click', '.delete-task').on('click', '.delete-task', function () {
        const taskId = $(this).data('task-id');
        const taskTitle = $(this).data('task-title');
        

        $('#deleteMessage').text(`Are you sure you want to delete "${taskTitle}"?`);
        $('#deleteId').val(taskId);
        $('#deleteType').val('task');
        $('#deleteModal').modal('show');
    });

  
    $('#confirmDelete').off('click').on('click', function () {
        const id = $('#deleteId').val();
        const type = $('#deleteType').val();
       

        if (type === 'tasklist') {
            $.ajax({
                url: `/TaskList/Delete/${id}`,
                type: 'DELETE',
                success: function (response) {
                    
                    if (response.success) {
                        $('#deleteModal').modal('hide');
                        loadTaskLists();
                        if (currentListId == id) {
                            currentListId = null;
                            currentListName = '';
                            $('#selectedListTitle').text('Select a task list');
                            $('#btnAddTask').prop('disabled', true);
                            $('#tasksContainer').html(`
                                <div class="text-center text-muted py-5">
                                    <i class="bi bi-folder2-open" style="font-size: 3rem;"></i>
                                    <p class="mt-3 mb-0">Select a task list to view tasks</p>
                                </div>
                            `);
                        }
                        alert(response.message);
                    } else {
                        alert(response.message);
                    }
                },
                error: function (xhr) {
                  
                    alert('Error deleting task list');
                }
            });
        } else if (type === 'task') {
            $.ajax({
                url: `/Task/Delete/${id}`,
                type: 'DELETE',
                success: function (response) {
                 
                    if (response.success) {
                        $('#deleteModal').modal('hide');
                        if (currentListId) {
                            loadTasks(currentListId);
                        }
                        alert(response.message);
                    } else {
                        alert(response.message);
                    }
                },
                error: function (xhr) {
                    console.error('Delete Task Error:', xhr);
                    alert('Error deleting task');
                }
            });
        }
    });
}


function loadTaskLists() {
    console.log('Loading task lists...');
    $.ajax({
        url: '/TaskList/GetAll',
        type: 'GET',
        success: function (response) {
            console.log('Load lists response:', response);
            if (response.success) {
                displayTaskLists(response.data);
            } else {
                alert('Error loading lists: ' + response.message);
            }
        },
        error: function (xhr, status, error) {
            
            alert('Error loading task lists');
        }
    });
}

// Display task lists
function displayTaskLists(lists) {
    const container = $('#taskListsContainer');
    container.empty();

    if (!lists || lists.length === 0) {
        container.html(`
            <div class="text-center text-muted py-4">
                <i class="bi bi-folder2-open" style="font-size: 2rem;"></i>
                <p class="mt-2 mb-0">No task lists</p>
                <small>Click "New List" to create one</small>
            </div>
        `);
        return;
    }

    lists.forEach(list => {
        const isActive = currentListId === list.id;
        const activeClass = isActive ? 'bg-primary text-white' : 'bg-white';

        const listHtml = `
            <div class="task-list-item mb-2 p-2 rounded ${activeClass}" 
                 data-list-id="${list.id}" 
                 data-list-name="${escapeHtml(list.name)}">
                <div class="d-flex justify-content-between align-items-center">
                    <div class="flex-grow-1" style="cursor: pointer;" onclick="selectTaskList(${list.id}, '${escapeHtml(list.name)}')">
                        <i class="bi bi-folder me-2"></i>
                        <span>${escapeHtml(list.name)}</span>
                        <small class="${isActive ? 'text-white-50' : 'text-muted'} ms-2">(${list.taskCount})</small>
                    </div>
                    <div>
                        <button class="btn btn-sm btn-link ${isActive ? 'text-white' : 'text-secondary'} edit-list" 
                                data-id="${list.id}" data-name="${escapeHtml(list.name)}">
                            <i class="bi bi-pencil"></i>
                        </button>
                        <button class="btn btn-sm btn-link ${isActive ? 'text-white' : 'text-danger'} delete-list" 
                                data-id="${list.id}" data-name="${escapeHtml(list.name)}">
                            <i class="bi bi-trash"></i>
                        </button>
                    </div>
                </div>
            </div>
        `;
        container.append(listHtml);
    });

    // If we have lists but no currentListId is set, select the first one
    if (!currentListId && lists.length > 0) {
      
        selectTaskList(lists[0].id, lists[0].name);
    }
}

// Select task list
window.selectTaskList = function (id, name) {
   
    currentListId = id;
    currentListName = name;
    $('#selectedListTitle').text(name);
    $('#btnAddTask').prop('disabled', false);

    console.log('Current list ID set to:', currentListId);

    // Load tasks for this list
    loadTasks(id);

    // Update active state
    $('.task-list-item').removeClass('bg-primary text-white').addClass('bg-white');
    $(`.task-list-item[data-list-id="${id}"]`).removeClass('bg-white').addClass('bg-primary text-white');

    // Update button colors
    $('.task-list-item.bg-primary .edit-list').removeClass('text-secondary').addClass('text-white');
    $('.task-list-item.bg-primary .delete-list').removeClass('text-danger').addClass('text-white');
    $('.task-list-item:not(.bg-primary) .edit-list').removeClass('text-white').addClass('text-secondary');
    $('.task-list-item:not(.bg-primary) .delete-list').removeClass('text-white').addClass('text-danger');
};



// Load tasks for a list
function loadTasks(listId) {
    console.log('Loading tasks for list ID:', listId);
    $.ajax({
        url: `/Task/GetTasks?listId=${listId}`,
        type: 'GET',
        success: function (response) {
           
            if (response.success) {
                displayTasks(response.data);
            } else {
                alert('Error loading tasks: ' + response.message);
            }
        },
        error: function (xhr, status, error) {
            console.error('Load Tasks Error:', xhr);
            alert('Error loading tasks');
        }
    });
}

// Display tasks
function displayTasks(tasks) {
    const container = $('#tasksContainer');
    container.empty();

    if (!tasks || tasks.length === 0) {
        container.html(`
            <div class="text-center text-muted py-5">
                <i class="bi bi-check2-square" style="font-size: 3rem;"></i>
                <p class="mt-3 mb-0">No tasks in this list</p>
                <small>Click "Add Task" to create one</small>
            </div>
        `);
        return;
    }

    // Separate active and completed tasks
    const activeTasks = tasks.filter(t => !t.isCompleted);
    const completedTasks = tasks.filter(t => t.isCompleted);

    if (activeTasks.length > 0) {
        container.append('<div class="mb-4"><h6 class="text-muted mb-3">Active Tasks</h6></div>');
        activeTasks.forEach(task => appendTaskItem(container, task, false));
    }

    if (completedTasks.length > 0) {
        container.append('<div><h6 class="text-muted mb-3 mt-4">Completed Tasks</h6></div>');
        completedTasks.forEach(task => appendTaskItem(container, task, true));
    }
}

// Append task item
function appendTaskItem(container, task, isCompleted) {
    const dueDate = task.dueDate ? new Date(task.dueDate).toLocaleDateString() : '';
    const starClass = task.isStarred ? 'bi-star-fill text-warning' : 'bi-star text-secondary';

    const taskHtml = `
        <div class="task-item card mb-2 ${isCompleted ? 'opacity-75' : ''}" data-task-id="${task.id}">
            <div class="card-body py-2">
                <div class="d-flex align-items-start">
                    <div class="form-check me-3 mt-1">
                        <input class="form-check-input task-checkbox" type="checkbox" 
                               data-task-id="${task.id}" ${isCompleted ? 'checked' : ''}>
                    </div>
                    <div class="flex-grow-1">
                        <div class="d-flex justify-content-between align-items-start">
                            <div>
                                <div class="d-flex align-items-center">
                                    <span class="task-title ${isCompleted ? 'text-decoration-line-through text-muted' : 'fw-bold'}">
                                        ${escapeHtml(task.title)}
                                    </span>
                                    ${!isCompleted ? `<i class="bi ${starClass} ms-2 star-icon" data-task-id="${task.id}" style="cursor: pointer;"></i>` : ''}
                                </div>
                                ${task.description ? `<small class="text-muted d-block">${escapeHtml(task.description)}</small>` : ''}
                                ${dueDate ? `<small class="text-muted d-block"><i class="bi bi-calendar"></i> ${dueDate}</small>` : ''}
                            </div>
                            <div>
                                <button class="btn btn-sm btn-outline-secondary edit-task me-1" data-task-id="${task.id}">
                                    <i class="bi bi-pencil"></i>
                                </button>
                                <button class="btn btn-sm btn-outline-danger delete-task" data-task-id="${task.id}" data-task-title="${escapeHtml(task.title)}">
                                    <i class="bi bi-trash"></i>
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    `;
    container.append(taskHtml);
}

// Helper function to escape HTML
function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}