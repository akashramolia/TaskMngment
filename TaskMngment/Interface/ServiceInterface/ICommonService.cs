using TaskMngment.Entity;

namespace TaskMngment.Interface.ServiceInterface
{
    public interface ICommonService
    {
        Task<List<TaskStatues>> GetAllTaskStatus();
        Task<List<Priority>> GetAllPriority();
    }
}
