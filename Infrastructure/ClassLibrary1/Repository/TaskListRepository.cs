
using Microsoft.EntityFrameworkCore;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Repository;

namespace GooglTask.Data.Repository
{
    public class TaskListRepository: ITaskListRepository
    {
        private readonly AppDbContext _context;

        public TaskListRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskList>> GetAllAsync()
        {
            return await _context.TaskLists.ToListAsync();
        }

        public async Task<TaskList> GetByIdAsync(int id)
        {
            return await _context.TaskLists.FindAsync(id);
        }

        public async Task AddAsync(TaskList list)
        {
            await _context.TaskLists.AddAsync(list);
        }
        public async Task UpdateAsync(TaskList list)
        {
            _context.TaskLists.Update(list);
        }
        public void Delete(TaskList list)
        {
            _context.TaskLists.Remove(list);
        }
    }
}
