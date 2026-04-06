using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Services
{
    public interface ITaskListService
    {
        Task<List<TaskList>> GetAllListsAsync(bool includeTasks);
        Task<TaskList> GetListByIdAsync(int id);

        Task AddListAsync(string name);
        Task<bool> UpdateListAsync(int id, string newName);
        Task DeleteListAsync(int id);

    }
}
