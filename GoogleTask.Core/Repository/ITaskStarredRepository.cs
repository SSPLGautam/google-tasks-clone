
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Repository
{
    public interface ITaskStarredRepository
    {
        Task<List<TaskItem>> GetStarredTasksAsync();
    }
}
