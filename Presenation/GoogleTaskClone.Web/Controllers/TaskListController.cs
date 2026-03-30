using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;
using GoogleTaskClone.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleTaskClone.Web.Controllers
{
    public class TaskListController : Controller
    {
        private readonly ITaskListService _taskListService;
        private readonly ITaskService _taskService;

        public TaskListController(ITaskListService taskListService, ITaskService taskService)
        {
            _taskListService = taskListService;
            _taskService = taskService;
        }

        // GET: TaskList/GetAll
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var taskLists = await _taskListService.GetAllListsAsync();
                var taskListVms = new List<TaskListVm>();

                foreach (var list in taskLists)
                {
                    var tasks = await _taskService.GetTasksByListIdAsync(list.Id);
                    taskListVms.Add(new TaskListVm
                    {
                        Id = list.Id,
                        Name = list.Name,
                        TaskCount = tasks.Count
                    });
                }

                return Json(new { success = true, data = taskListVms });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: TaskList/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] TaskListVm taskListVm)
        {
            try
            {
                Console.WriteLine($"Creating task list: Name={taskListVm.Name}");

                if (string.IsNullOrEmpty(taskListVm.Name))
                    return Json(new { success = false, message = "List name is required" });

                await _taskListService.AddListAsync(taskListVm.Name);

                var lists = await _taskListService.GetAllListsAsync();
                var newList = lists.FirstOrDefault(l => l.Name == taskListVm.Name);

                if (newList == null)
                    return Json(new { success = false, message = "Failed to create task list" });

                var newListVm = new TaskListVm
                {
                    Id = newList.Id,
                    Name = newList.Name,
                    TaskCount = 0
                };

                return Json(new { success = true, message = "Task list created successfully", data = newListVm });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating task list: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }


        // PUT: TaskList/Update
        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] TaskListVm taskListVm)
        {
            try
            {
                if (id != taskListVm.Id)
                    return Json(new { success = false, message = "ID mismatch" });

                // Since your service doesn't have update method, we need to add it
                // For now, we'll return a message
                return Json(new { success = false, message = "Update functionality needs to be added to service layer" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // DELETE: TaskList/Delete
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _taskListService.DeleteListAsync(id);
                return Json(new { success = true, message = "Task list deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: TaskList/GetById
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var taskList = await _taskListService.GetListByIdAsync(id);
                if (taskList == null)
                    return Json(new { success = false, message = "Task list not found" });

                var tasks = await _taskService.GetTasksByListIdAsync(id);
                var taskListVm = new TaskListVm
                {
                    Id = taskList.Id,
                    Name = taskList.Name,
                    TaskCount = tasks.Count
                };

                return Json(new { success = true, data = taskListVm });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}