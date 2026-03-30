using System;
using System.Collections.Generic;
using System.Text;
using GoogleTask.Core.Data;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;

namespace GoogleTask.Services
{
    public class TaskService: ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            return await _unitOfWork.Tasks.GetAllAsync();
        }

        public async Task<List<TaskItem>> GetTasksByListIdAsync(int listId)
        {
            return await _unitOfWork.Tasks.GetByListIdAsync(listId);
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task != null)
            {
                _unitOfWork.Tasks.Delete(task);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ToggleCompleteAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ToggleStarAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (task != null)
            {
                task.IsStarred = !task.IsStarred;
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }

}

