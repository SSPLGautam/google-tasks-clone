
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Services
{
    public interface IStarredTask
    {
        Task<List<TaskItem>> GetStarredTasksAsync();
    }
}
