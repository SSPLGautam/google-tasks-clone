
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Repository;

public interface ITaskListRepository
{
    Task<List<TaskList>> GetAllAsync(bool includeTasks);
    Task<TaskList> GetByIdAsync(int id);

    Task AddAsync(TaskList list);

    Task UpdateAsync(TaskList list);
    void Delete(TaskList list);
}
