using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Domain;

namespace GoogleTask.Core.Repository;

public  interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<List<TaskItem>> GetByListIdAsync(int listId);
    Task<TaskItem> GetByIdAsync(int id);
    Task AddAsync(TaskItem task);
    void Delete(TaskItem task);

}
