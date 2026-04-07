
using GoogleTask.Core.Domain;
using GoogleTask.Core.Repository;
using GoogleTask.Core.Services;
using GoogleTask.Data.Repository;

namespace GoogleTask.Services
{
    public class StarredTask : IStarredTask
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskStarredRepository _taskStarredRepository  ;

        public StarredTask(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _taskStarredRepository = unitOfWork.TaskStarredsRepository;
        }    
        public async Task<List<TaskItem>> GetStarredTasksAsync()
        {
            return await _taskStarredRepository.GetStarredTasksAsync();
        }
    }
}
