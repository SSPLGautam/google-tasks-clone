using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Repository;

namespace GoogleTask.Core.Repository
{
    public interface IUnitOfWork
    {
        ITaskRepository Tasks { get;  }
        ITaskListRepository TaskLists { get; }

        Task<int> SaveChangesAsync();

    }
}
