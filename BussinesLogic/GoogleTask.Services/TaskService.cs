using GoogleTask.Core.Repository;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;

namespace GoogleTask.Services
{
    public class TaskService : ITaskService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskRepository _taskRepository;
        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _taskRepository = unitOfWork.TasksRepository;
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<List<TaskItem>> GetTasksByListIdAsync(int listId)
        {
            return await _taskRepository.GetByListIdAsync(listId);
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            await _taskRepository.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task != null)
            {
                _taskRepository.Delete(task);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ToggleCompleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ToggleStarAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task != null)
            {
                task.IsStarred = !task.IsStarred;
                await _unitOfWork.SaveChangesAsync();
            }
        }
        //public async Task MoveTaskAsync(int taskId, int newListId)
        //{
        //    var task = await _taskRepository.GetByIdAsync(taskId);

        //    if (task != null)
        //    {
        //        task.TaskListId = newListId;
        //        await _unitOfWork.SaveChangesAsync();
        //    }
        //} 
        public async Task MoveTaskAsync(int taskId, int newListId)
        {
            var allTasks = await _taskRepository.GetAllAsync();

            var task = allTasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return;

            int oldListId = task.TaskListId;

            task.TaskListId = newListId;

            var subTasks = allTasks.Where(t => t.ParentTaskId == taskId).ToList();

            foreach (var sub in subTasks)
            {
                sub.TaskListId = newListId;
            }

            await _unitOfWork.SaveChangesAsync();

            var oldListTasks = (await _taskRepository.GetByListIdAsync(oldListId)).OrderBy(t => t.Order).ToList();
            for (int i = 0; i < oldListTasks.Count; i++)
                oldListTasks[i].Order = i + 1;

            var newListTasks = (await _taskRepository.GetByListIdAsync(newListId)).OrderBy(t => t.Order).ToList();
            for (int i = 0; i < newListTasks.Count; i++)
                newListTasks[i].Order = i + 1;

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateTaskOrderAsync(List<int> taskIds)
        {
            for (int i = 0; i < taskIds.Count; i++)
            {
                var task = await _taskRepository.GetByIdAsync(taskIds[i]);

                if (task != null)
                {
                    task.Order = i + 1;
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }

}

