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
            _taskRepository = unitOfWork.TasksRepository ;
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
            var task = await _taskRepository    .GetByIdAsync(id);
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
    }

}

