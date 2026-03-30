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

        // GET: Task/Index
        public async Task<IActionResult> Index(int? listId)
        {
            var taskLists = await _taskListService.GetAllListsAsync();

            
            var taskListVms = taskLists.Select(l => new TaskListVm
            {
                Id = l.Id,
                Name = l.Name,
                TaskCount = l.Tasks?.Count ?? 0
            }).ToList();

            ViewBag.TaskLists = taskListVms;
            ViewBag.SelectedListId = listId ?? (taskListVms.Any() ? taskListVms.First().Id : 0);

            if (listId.HasValue && listId.Value > 0)
            {
                var tasks = await _taskService.GetTasksByListIdAsync(listId.Value);
                var taskVms = tasks.Select(t => new TaskVm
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
            }

            return View(new List<TaskVm>());
        }

        // GET: Task/GetTasks
        [HttpGet]
        public async Task<IActionResult> GetTasks(int listId)
        {
            try
            {
                var tasks = await _taskService.GetTasksByListIdAsync(listId);
                var taskVms = tasks.Select(t => new TaskVm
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] TaskVm taskVm)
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
        // PUT: Task/Update
        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] TaskVm taskVm)
        {
            try
            {
                if (id != taskVm.Id)
                    return Json(new { success = false, message = "ID mismatch" });

               
                var tasks = await _taskService.GetAllTasksAsync();
                var existingTask = tasks.FirstOrDefault(t => t.Id == id);

                if (existingTask == null)
                    return Json(new { success = false, message = "Task not found" });

           
                existingTask.Title = taskVm.Title;
                existingTask.Description = taskVm.Description;
                existingTask.DueDate = (DateTime)taskVm.DueDate;

             
                await _taskService.AddTaskAsync(existingTask);

                var updatedTaskVm = new TaskVm
                {
                    Id = existingTask.Id,
                    Title = existingTask.Title,
                    Description = existingTask.Description,
                    DueDate = existingTask.DueDate,
                    TaskListId = existingTask.TaskListId,
                    IsCompleted = existingTask.IsCompleted,
                    IsStarred = existingTask.IsStarred
                };

                return Json(new { success = true, message = "Task updated successfully", data = updatedTaskVm });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // DELETE: Task/Delete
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

        // POST: Task/ToggleComplete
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

        // POST: Task/ToggleStar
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

        // GET: Task/GetTask
        [HttpGet]
        public async Task<IActionResult> GetTask(int id)
        {
            try
            {
                var tasks = await _taskService.GetAllTasksAsync();
                var task = tasks.FirstOrDefault(t => t.Id == id);

                if (task == null)
                    return Json(new { success = false, message = "Task not found" });

                var taskVm = new TaskVm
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
    }
}