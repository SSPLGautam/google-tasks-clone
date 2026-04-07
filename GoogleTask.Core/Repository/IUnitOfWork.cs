using System;


namespace GoogleTask.Core.Repository
{
    public interface IUnitOfWork
    {
        ITaskRepository TasksRepository { get;  }
        ITaskListRepository TaskListsRepository { get; }
        ITaskStarredRepository TaskStarredsRepository { get; }
        Task<int> SaveChangesAsync();

    }
}
