
using GoogleTask.Core.Domain;
using GoogleTask.Core.Repository;
using GooglTask.Data;
using Microsoft.EntityFrameworkCore;

namespace GoogleTask.Data.Repository
{
    public  class TaskStarredRepository: ITaskStarredRepository
    {

        private readonly AppDbContext _context;

        public TaskStarredRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetStarredTasksAsync()
        {
            return await _context.TasksItems
                .Where(t => t.IsStarred)
                .ToListAsync();
        }
    }
    }

