using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Services
{
    public interface ITaskListService
    {
        Task<List<TaskList>> GetAllListsAsync();
        Task<TaskList> GetListByIdAsync(int id);

        Task AddListAsync(string name);
        Task DeleteListAsync(int id);

    }
}
