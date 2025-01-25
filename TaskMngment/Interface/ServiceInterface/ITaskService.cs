using TaskMngment.Entity;
using TaskMngment.Model;

namespace TaskMngment.Interface.ServiceInterface
{
    public interface ITaskService
    {
        Task<TaskManagement> Save(TaskManagementModel model, string? userId);
        Task<IEnumerable<TaskManagement?>> GetAll(int companyId);
        Task<TaskManagement?> GetById(int companyId, int id);
        Task<IEnumerable<TaskManagement?>> GetByAnyField(int companyId, string text);
        Task<IEnumerable<TaskManagement?>> GetByTaskNo(int companyId, string taskNO);
        Task<IEnumerable<TaskManagement?>> GetByName(int companyId, string name);
        Task<IEnumerable<TaskManagement?>> GetByDescription(int companyId, string description);
    }
}
