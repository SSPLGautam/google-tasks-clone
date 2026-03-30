using GoogleTask.Core.Data;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Repository;
using GooglTask.Data;
using Microsoft.EntityFrameworkCore;

namespace GooglTask.Data.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _context.TasksItems.ToListAsync();
        }

        public async Task<List<TaskItem>> GetByListIdAsync(int listId)
        {
            return await _context.TasksItems
                .Where(t => t.TaskListId == listId)
                .ToListAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await _context.TasksItems.FindAsync(id);
        }

        public async Task AddAsync(TaskItem task)
        {
            await _context.TasksItems.AddAsync(task);
        }

        public void Delete(TaskItem task)
        {
            _context.TasksItems.Remove(task);
        }
    }
}