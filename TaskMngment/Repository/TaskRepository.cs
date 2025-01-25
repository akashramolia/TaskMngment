using Dapper;
using System.Data.SqlClient;
using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;

namespace TaskMngment.Repository
{
    public class TaskRepository : GenericRepository<TaskManagement>, ITaskRepository
    {
        public TaskRepository(SqlConnection connection) : base(connection)
        {
        }


        public async Task<TaskManagement> Save(TaskManagement model, string? userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Name", model.Name, System.Data.DbType.String);
            parameters.Add("@Description", model.Description, System.Data.DbType.String);
            parameters.Add("@TaskStatusId", model.TaskStatusId, System.Data.DbType.Int16);
            parameters.Add("@TaskId", model.TaskId, System.Data.DbType.Int64);
            parameters.Add("@TaskNo", model.TaskNo, System.Data.DbType.String);
            parameters.Add("@AssigneeId", model.AssigneeId, System.Data.DbType.String);
            parameters.Add("@PriorityId", model.PriorityId, System.Data.DbType.Int16);
            parameters.Add("@CompanyId", model.CompanyId, System.Data.DbType.Int32);
            parameters.Add("@UserId", userId, System.Data.DbType.String);
            return await this.UpsertWithParaAsync("sp_save_task", model, parameters);
        }

        public async Task<IEnumerable<TaskManagement?>> GetAll(int companyId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            return (await this.GetAsync("sp_get_task_all", parameters));
        }

        public async Task<TaskManagement?> GetById(int companyId, int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            parameters.Add("@Id", id, System.Data.DbType.Int32);
            return (await this.GetAsync("sp_get_task_byId", parameters)).FirstOrDefault();
        }


        public async Task<IEnumerable<TaskManagement?>> GetByAnyField(int companyId, string text)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            parameters.Add("@Text", text, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_task_byAnyField", parameters));
        }


        public async Task<IEnumerable<TaskManagement?>> GetByTaskNo(int companyId, string taskNO)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            parameters.Add("@TaskNo", taskNO, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_task_byTaskNo", parameters));
        }


        public async Task<IEnumerable<TaskManagement?>> GetByName(int companyId, string name)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            parameters.Add("@Name", name, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_task_byName", parameters));
        }


        public async Task<IEnumerable<TaskManagement?>> GetByDescription(int companyId, string description)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            parameters.Add("@Description", description, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_task_byName", parameters));
        }



    }
}
