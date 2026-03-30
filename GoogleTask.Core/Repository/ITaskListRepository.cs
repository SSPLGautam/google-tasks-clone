
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Repository
{
    public interface ITaskListRepository
    {
        Task<List<TaskList>> GetAllAsync();
        Task<TaskList> GetByIdAsync(int id);

        Task AddAsync(TaskList list);
        void Delete(TaskList list);
    }
}
