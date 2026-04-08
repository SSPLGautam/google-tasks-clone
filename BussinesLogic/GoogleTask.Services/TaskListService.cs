
using GoogleTask.Core.Repository;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;
         
namespace GoogleTask.Services
{
   public class TaskListService: ITaskListService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskListRepository _taskListRepository;

        public TaskListService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _taskListRepository = unitOfWork.TaskListsRepository;
        }

        public async Task<List<TaskList>> GetAllListsAsync(bool includeTasks)
        {
            return await _taskListRepository.GetAllAsync(includeTasks);
        }

        public async Task<TaskList> GetListByIdAsync(int id)
        {
            return await _taskListRepository.GetByIdAsync(id);
        }

        public async Task AddListAsync(string name)
        {
            var list = new TaskList
            {
                Name = name
            };

            await _taskListRepository.AddAsync(list);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<bool> UpdateListAsync(int id, string newName)
        {
            var list = await _taskListRepository.GetByIdAsync(id);

            if (list == null)
                return false;

            list.Name = newName;

          

            await _unitOfWork.SaveChangesAsync(); 

            return true;
        }
        public async Task DeleteListAsync(int id)
        {
            var list = await _unitOfWork.TaskListsRepository.GetByIdAsync(id);

            if (list != null)
            {
                _unitOfWork.TaskListsRepository.Delete(list);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
