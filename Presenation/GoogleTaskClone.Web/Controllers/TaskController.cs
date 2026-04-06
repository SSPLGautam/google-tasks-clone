using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;
using GoogleTaskClone.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleTaskClone.Web.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly ITaskListService _taskListService;

        public TaskController(ITaskService taskService, ITaskListService taskListService)
        {
            _taskService = taskService;
            _taskListService = taskListService;
        }

        //Get Methood Index
        public async Task<IActionResult> Index(int? listId)
        {
            var taskLists = await _taskListService.GetAllListsAsync(true);


            var taskListVms = taskLists.Select(l => new TaskListViewModel
            {
                Id = l.Id,
                Name = l.Name,
                TaskCount = l.Tasks?.Count ?? 0
            }).ToList();

            /*// my list goes to sidebar ok..
            ViewBag.TaskLists = taskListVms;
            //  now we select and cheack ki uuser n konse list select ki h ...
            ViewBag.SelectedListId = listId ?? (taskListVms.Any() ? taskListVms.First().Id : 0);
            //  now we cheack listId is exsit or not 
            if (listId.HasValue && listId.Value > 0)
            {
                var tasks = await _taskService.GetTasksByListIdAsync(listId.Value);
            // we get task from db and now we convert db model to viewmodel...
                var taskVms = tasks.Select(t => new TaskViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    TaskListId = t.TaskListId,
                    IsCompleted = t.IsCompleted,
                    IsStarred = t.IsStarred
                }).ToList();

                return View(taskVms);
            }*/

            return View(taskListVms);
        }

        // GetTasks
        [HttpGet]
        public async Task<IActionResult> GetTasks(int listId)
        {
            try
            {
                var tasks = await _taskService.GetTasksByListIdAsync(listId);
                // we get task by list id and then convert db model to viewtask model 
                var taskVms = tasks.Select(t => new TaskViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    TaskListId = t.TaskListId,
                    IsCompleted = t.IsCompleted,
                    IsStarred = t.IsStarred
                }).ToList();

                return Json(new { success = true, data = taskVms });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        // MULTIPLE LISTS meethood
        [HttpPost]
        public async Task<IActionResult> GetTasksByMultipleLists([FromBody] List<int> listIds)
        {
            var result = new List<object>();

            foreach (var id in listIds)
            {
                var list = await _taskListService.GetListByIdAsync(id);
                var tasks = await _taskService.GetTasksByListIdAsync(id);

                result.Add(new
                {
                    ListId = list.Id,
                    ListName = list.Name,
                    Tasks = tasks.Select(t => new TaskViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        DueDate = t.DueDate,
                        TaskListId = t.TaskListId,
                        IsCompleted = t.IsCompleted,
                        IsStarred = t.IsStarred
                    }).ToList()
                });
            }

            return PartialView("_TaskListPartial", result);
        }

        //CreateTask
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] TaskViewModel taskVm)
        {
            try
            {
                if (taskVm == null)
                    return Json(new { success = false, message = "No data received" });

                if (string.IsNullOrEmpty(taskVm.Title))
                    return Json(new { success = false, message = "Title required" });

                if (taskVm.TaskListId <= 0)
                    return Json(new { success = false, message = "Invalid TaskListId" });

                var task = new TaskItem
                {
                    Title = taskVm.Title,
                    Description = taskVm.Description ?? "",
                    DueDate = taskVm.DueDate ?? DateTime.Now,
                    TaskListId = taskVm.TaskListId
                };

                await _taskService.AddTaskAsync(task);

                return Json(new { success = true, message = "Task added" });
            }
            catch (Exception ex)
            {

                return Json(new { success = false, message = ex.Message });
            }
        }



        //DeleteTask 
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _taskService.DeleteTaskAsync(id);
                return Json(new { success = true, message = "Task deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //CompleteTaskToggle
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            try
            {
                await _taskService.ToggleCompleteAsync(id);
                return Json(new { success = true, message = "Task status updated" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        //Toggle Star Methood
        [HttpPost]
        public async Task<IActionResult> ToggleStar(int id)
        {
            try
            {
                await _taskService.ToggleStarAsync(id);
                return Json(new { success = true, message = "Task star status updated" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetTasksPartial(int listId)
        {
            var list = await _taskListService.GetListByIdAsync(listId);
            var tasks = await _taskService.GetTasksByListIdAsync(listId);

            var result = new List<object>
    {
        new
        {
            ListId = list.Id,
            ListName = list.Name,
            Tasks = tasks.Select(t => new TaskViewModel
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                TaskListId = t.TaskListId,
                IsCompleted = t.IsCompleted,
                IsStarred = t.IsStarred
            }).ToList()
        }
    };

            return PartialView("_TaskListPartial", result);
        }


        // STARRED 
        [HttpGet]
        public async Task<IActionResult> GetStarredTasks()
        {
            // TODO: Optimize this by adding a method in the service to get only starred tasks instead of fetching all and filtering in memory
            var tasks = await _taskService.GetAllTasksAsync();

            var taskViewModelList = new List<TaskViewModel>();

            foreach (var task in tasks.Where(x => x.IsStarred))
            {
                var taskVm = new TaskViewModel()
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    TaskListId = task.TaskListId,
                    IsCompleted = task.IsCompleted,
                    IsStarred = task.IsStarred
                };

                taskViewModelList.Add(taskVm);
            }

            /*  var lists = await _taskListService.GetAllListsAsync(true);

              var result = lists.Select(list => new
              {
                  ListId = list.Id,
                  ListName = list.Name,
                  Tasks = tasks
                      .Where(t => t.TaskListId == list.Id && t.IsStarred)
                      .Select(t => new TaskViewModel
                      {
                          Id = t.Id,
                          Title = t.Title,
                          Description = t.Description,
                          DueDate = t.DueDate,
                          TaskListId = t.TaskListId,
                          IsCompleted = t.IsCompleted,
                          IsStarred = t.IsStarred
                      }).ToList()
              })
              .Where(g => g.Tasks.Any())
              .ToList();*/

            return PartialView("_StarredTasksView", taskViewModelList);
        }

        //Get TaskBy Id methood
        [HttpGet]
        public async Task<IActionResult> GetTask(int id)
        {
            try
            {
                var tasks = await _taskService.GetAllTasksAsync();
                var task = tasks.FirstOrDefault(t => t.Id == id);

                if (task == null)
                    return Json(new { success = false, message = "Task not found" });

                var taskVm = new TaskViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    TaskListId = task.TaskListId,
                    IsCompleted = task.IsCompleted,
                    IsStarred = task.IsStarred
                };

                return Json(new { success = true, data = taskVm });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        //All Task Grooup its use All item 
        [HttpGet]
        public async Task<IActionResult> GetAllTasksGrouped()
        {
            var lists = await _taskListService.GetAllListsAsync(true);
            var result = new List<object>();

            foreach (var list in lists)
            {
                var tasks = await _taskService.GetTasksByListIdAsync(list.Id);

                result.Add(new
                {
                    ListId = list.Id,
                    ListName = list.Name,
                    Tasks = tasks.Select(t => new TaskViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        DueDate = t.DueDate,
                        TaskListId = t.TaskListId,
                        IsCompleted = t.IsCompleted,
                        IsStarred = t.IsStarred
                    }).ToList()
                });
            }

            return PartialView("_TaskListPartial", result);
        }

    }
}

