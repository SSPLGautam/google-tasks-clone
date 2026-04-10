using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;
using GoogleTaskClone.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GoogleTaskClone.Web.Controllers
{

    public class TaskListController : Controller
    {
        #region Fields
        private readonly ITaskListService _taskListService;
        private readonly ITaskService _taskService;
        #endregion
        #region Constructor
        public TaskListController(ITaskListService taskListService, ITaskService taskService)
        {
            _taskListService = taskListService;
            _taskService = taskService;
        }
        #endregion
        #region List Methods
        //GetAllLists 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var taskLists = await _taskListService.GetAllListsAsync(true);
                var taskListVms = new List<TaskListViewModel>();

                foreach (var list in taskLists)
                {
                    var tasks = await _taskService.GetTasksByListIdAsync(list.Id);
                    taskListVms.Add(new TaskListViewModel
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

        // Create New List Methood
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] TaskListViewModel taskListVm)
        {
            try
            {
                Console.WriteLine($"Creating task list: Name={taskListVm.Name}");

                if (string.IsNullOrEmpty(taskListVm.Name))
                    return Json(new { success = false, message = "List name is required" });

                await _taskListService.AddListAsync(taskListVm.Name);

                var lists = await _taskListService.GetAllListsAsync(true);
                var newList = lists.FirstOrDefault(l => l.Name == taskListVm.Name);

                if (newList == null)
                    return Json(new { success = false, message = "Failed to create task list" });

                var newListVm = new TaskListViewModel
                {
                    Id = newList.Id,
                    Name = newList.Name,
                    TaskCount = 0
                };

                return Json(new { success = true, message = "Task list created successfully", data = newListVm });
            }
            catch (Exception ex)
            {
                
                return Json(new { success = false, message = ex.Message });
            }
        }
        //Update method
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] TaskListViewModel vm)
        {
            try
            {
                if (vm == null || vm.Id == 0 || string.IsNullOrWhiteSpace(vm.Name))
                {
                    return Json(new { success = false, message = "Invalid data" });
                }

                var result = await _taskListService.UpdateListAsync(vm.Id, vm.Name);

                if (!result)
                {
                    return Json(new { success = false, message = "List not found" });
                }

                return Json(new { success = true, message = "Updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //Delete Methood for List
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var list = await _taskListService.GetListByIdAsync(id);

            if (list.Name == "My Tasks")
            {
                return Json(new { success = false, message = "Cannot delete default list" });
            }

            await _taskListService.DeleteListAsync(id);

            return Json(new { success = true });
        }

        // GetListById methood
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var taskList = await _taskListService.GetListByIdAsync(id);
                if (taskList == null)
                    return Json(new { success = false, message = "Task list not found" });

                var tasks = await _taskService.GetTasksByListIdAsync(id);
                var taskListVm = new TaskListViewModel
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

        //[HttpGet]
        //public async Task<IActionResult> GetAllPartial()
        //{
        //    var lists = await _taskListService.GetAllListsAsync(true);

        //    var vm = new List<TaskListViewModel>();

        //    foreach (var list in lists)
        //    {
        //        var tasks = await _taskService.GetTasksByListIdAsync(list.Id);

        //        vm.Add(new TaskListViewModel
        //        {
        //            Id = list.Id,
        //            Name = list.Name,
        //            TaskCount = tasks.Count
        //        });    
        //    }

        //    return PartialView("_TaskListsPartial", vm);
        //}
        [HttpGet]
        public async Task<IActionResult> GetAllPartial()
        {
            var lists = await _taskListService.GetAllListsAsync(true);

            var vm = lists.Select(list => new TaskListViewModel
            {
                Id = list.Id,
                Name = list.Name,
                TaskCount = list.Tasks?.Count ?? 0
            }).ToList();

            return PartialView("_TaskListsPartial", vm);
        }
    }
        #endregion
}