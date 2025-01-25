using Mapster;
using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Model;

namespace TaskMngment.Service
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository taskRepository;
        public TaskService(ITaskRepository taskRepository)
        {
            this.taskRepository = taskRepository;
        }
        public async Task<IEnumerable<TaskManagement?>> GetAll(int companyId)
        {
            return await taskRepository.GetAll(companyId);
        }

        public async Task<IEnumerable<TaskManagement?>> GetByAnyField(int companyId, string text)
        {
            return await taskRepository.GetByAnyField(companyId, text);
        }

        public async Task<IEnumerable<TaskManagement?>> GetByDescription(int companyId, string description)
        {
            return await taskRepository.GetByDescription(companyId, description);
        }

        public async Task<TaskManagement?> GetById(int companyId, int id)
        {
            return await taskRepository.GetById(companyId, id);
        }

        public async Task<IEnumerable<TaskManagement?>> GetByName(int companyId, string name)
        {
            return await taskRepository.GetByName(companyId, name);
        }

        public async Task<IEnumerable<TaskManagement?>> GetByTaskNo(int companyId, string taskNO)
        {
            return await taskRepository.GetByTaskNo(companyId,taskNO);
        }

        public async Task<TaskManagement> Save(TaskManagementModel model, string? userId)
        {
            return await taskRepository.Save(model.Adapt<TaskManagement>(), userId);
        }

       
    }
}
