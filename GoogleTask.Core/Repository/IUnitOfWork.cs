using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Repository;

namespace GoogleTask.Core.Data
{
    public interface IUnitOfWork
    {
        ITaskRepository Tasks { get;  }
        ITaskListRepository TaskLists { get; }

        Task<int> SaveChangesAsync();

    }
}
