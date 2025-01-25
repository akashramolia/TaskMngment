using TaskMngment.Entity;

namespace TaskMngment.Interface.RepositoryInterface
{
    public interface ITaskRepository :IGenericRepository<TaskManagement>
    {
        Task<TaskManagement> Save(TaskManagement model, string? userId);
        Task<IEnumerable<TaskManagement?>> GetAll(int companyId);
        Task<TaskManagement?> GetById(int companyId, int id);
        Task<IEnumerable<TaskManagement?>> GetByAnyField(int companyId, string text);
        Task<IEnumerable<TaskManagement?>> GetByTaskNo(int companyId, string taskNO);
        Task<IEnumerable<TaskManagement?>> GetByName(int companyId, string name);
        Task<IEnumerable<TaskManagement?>> GetByDescription(int companyId, string description);
    }
}
