
using GoogleTask.Core.Data;
using GoogleTask.Core.Domain;
using GoogleTask.Core.Services;

namespace GoogleTask.Services
{
   public class TaskListService: ITaskListService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TaskListService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskList>> GetAllListsAsync()
        {
            var lists = await _unitOfWork.TaskLists.GetAllAsync();

            //  CREATE DEFAULT LIST IF EMPTY
            if (!lists.Any())
            {
                var defaultList = new TaskList
                {
                    Name = "My Tasks"
                };

                await _unitOfWork.TaskLists.AddAsync(defaultList);
                await _unitOfWork.SaveChangesAsync();

                // reload after insert
                lists = await _unitOfWork.TaskLists.GetAllAsync();
            }

            return lists;
        }

        public async Task<TaskList> GetListByIdAsync(int id)
        {
            return await _unitOfWork.TaskLists.GetByIdAsync(id);
        }

        public async Task AddListAsync(string name)
        {
            var list = new TaskList
            {
                Name = name
            };

            await _unitOfWork.TaskLists.AddAsync(list);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteListAsync(int id)
        {
            var list = await _unitOfWork.TaskLists.GetByIdAsync(id);

            if (list != null)
            {
                _unitOfWork.TaskLists.Delete(list);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
