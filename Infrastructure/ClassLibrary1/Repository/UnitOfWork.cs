using GoogleTask.Core.Repository;
using GoogleTask.Data.Repository;
using GooglTask.Data.Repositories;

namespace GooglTask.Data.Repository
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly AppDbContext _context;
        private  ITaskRepository _taskRepository;
        private  ITaskListRepository _taskListRepository;
        private  ITaskStarredRepository _taskStarredRepository;
      
        public UnitOfWork(AppDbContext context) => _context = context;
        
        public ITaskRepository TasksRepository => _taskRepository ??= new TaskRepository(_context);   
        public ITaskListRepository TaskListsRepository => _taskListRepository ??= new TaskListRepository(_context);
        public ITaskStarredRepository TaskStarredsRepository => _taskStarredRepository ??= new TaskStarredRepository(_context);
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
