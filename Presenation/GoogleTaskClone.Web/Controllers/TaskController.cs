using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;
using GoogleTaskClone.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace GoogleTaskClone.Web.Controllers
{
    public class TaskController : Controller
    {
        #region Fields
        private readonly ITaskService _taskService;
        private readonly ITaskListService _taskListService;
        private readonly IStarredTask _starredTaskService;
        #endregion
        #region Constructor
        public TaskController(ITaskService taskService, ITaskListService taskListService, IStarredTask starredTaskService)
        {
            _taskService = taskService;
            _taskListService = taskListService;
            _starredTaskService = starredTaskService;
        }
        #endregion

        #region Task List Methods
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
        
        [HttpPost]
        public async Task<IActionResult> GetTasksByMultipleLists([FromBody] List<int> listIds)
        {
            var result = new List<object>();

            foreach (var id in listIds)
            {
                var list = await _taskListService.GetListByIdAsync(id);
                var tasks = await _taskService.GetTasksByListIdAsync(id);

                var taskVms = tasks
                    .Where(t => t.ParentTaskId == null) 
                    .OrderBy(t => t.Order)
                    .Select(t => new TaskViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        DueDate = t.DueDate,
                        TaskListId = t.TaskListId,
                        IsCompleted = t.IsCompleted,
                        IsStarred = t.IsStarred,

                    
                        SubTasks = tasks
                            .Where(st => st.ParentTaskId == t.Id)
                            .OrderBy(st => st.Order)
                            .Select(st => new TaskViewModel
                            {
                                Id = st.Id,
                                Title = st.Title,
                                Description = st.Description,
                                DueDate = st.DueDate,
                                TaskListId = st.TaskListId,
                                IsCompleted = st.IsCompleted,
                                IsStarred = st.IsStarred,
                                ParentTaskId = st.ParentTaskId
                            }).ToList()
                    }).ToList();

                result.Add(new
                {
                    ListId = list.Id,
                    ListName = list.Name,
                    Tasks = taskVms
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


        // Starred Task methood 

        [HttpGet]
        public async Task<IActionResult> GetStarredTasks()
        {
            try
            {
                var tasks = await _starredTaskService.GetStarredTasksAsync() ?? new List<TaskItem>();

                var taskViewModelList = tasks.Select(task => new TaskViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    DueDate = task.DueDate,
                    TaskListId = task.TaskListId,
                    IsCompleted = task.IsCompleted,
                    IsStarred = task.IsStarred
                }).ToList();

                return PartialView("_StarredTasksView", taskViewModelList);
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message + " | INNER: " + ex.InnerException?.Message);
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetTask(int listId)
        {
            try
            {
                var tasks = await _taskService.GetTasksByListIdAsync(listId);

                var taskVms = tasks
                    .Where(t => t.ParentTaskId == null) 
                    .OrderBy(t => t.Order)
                    .Select(t => new TaskViewModel
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        DueDate = t.DueDate,
                        TaskListId = t.TaskListId,
                        IsCompleted = t.IsCompleted,
                        IsStarred = t.IsStarred,

                       
                        SubTasks = tasks
                            .Where(st => st.ParentTaskId == t.Id)
                            .OrderBy(st => st.Order)
                            .Select(st => new TaskViewModel
                            {
                                Id = st.Id,
                                Title = st.Title,
                                Description = st.Description,
                                DueDate = st.DueDate,
                                TaskListId = st.TaskListId,
                                IsCompleted = st.IsCompleted,
                                IsStarred = st.IsStarred,
                                ParentTaskId = st.ParentTaskId
                            }).ToList()
                    }).ToList();
                             
                return Json(new { success = true, data = taskVms });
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
       //    MOVE TASK BETWEEN LISTS  
        [HttpPost]
        public async Task<IActionResult> MoveTask(int taskId, int newListId)
        {
            try
            {
                await _taskService.MoveTaskAsync(taskId, newListId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTaskOrder([FromBody] List<int> taskIds)
        {
            try
            {
                await _taskService.UpdateTaskOrderAsync(taskIds);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateSubTask([FromBody] TaskViewModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Title))
                    return Json(new { success = false, message = "Title required" });

                var subTask = new TaskItem
                {
                    Title = model.Title,
                    Description = "",
                    DueDate = DateTime.Now,
                    TaskListId = model.TaskListId,
                    ParentTaskId = model.ParentTaskId, 
                    Order = 0
                };

                await _taskService.AddTaskAsync(subTask);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }  

        #endregion
}
