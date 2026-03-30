using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Data;
using GoogleTask.Core.Repository;
using GooglTask.Data.Repositories;

namespace GooglTask.Data.Repository
{
    public class UnitOfWork: IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ITaskRepository Tasks { get; }
        public ITaskListRepository TaskLists { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Tasks = new TaskRepository(_context);
            TaskLists = new TaskListRepository(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
