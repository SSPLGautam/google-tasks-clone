
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Services
{
  public interface ITaskService
    {
        Task<List<TaskItem>> GetAllTasksAsync();
        Task<List<TaskItem>> GetTasksByListIdAsync(int listId);

        Task AddTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);

        Task ToggleCompleteAsync(int id);
        Task ToggleStarAsync(int id);
        Task MoveTaskAsync(int taskId, int newListId);
        Task UpdateTaskOrderAsync(List<int> taskIds);

    }
}
