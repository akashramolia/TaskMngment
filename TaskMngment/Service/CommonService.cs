using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TaskMngment.Entity;
using TaskMngment.Interface.ServiceInterface;

namespace TaskMngment.Service
{
    public class CommonService : ICommonService
    {
        private readonly IConfiguration configuration;
        public CommonService(IConfiguration configuration)
        {

            this.configuration = configuration;

        }

        public async Task<List<TaskStatues>> GetAllTaskStatus()
        {
            List<TaskStatues> list = new List<TaskStatues>();
            using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var parameter = new DynamicParameters();
                var result = await connection.QueryAsync<TaskStatues>("dbo.[sp_get_taskstatus_all]", parameter, commandType: CommandType.StoredProcedure);
                if (result == null) return null;
                list = result.ToList();
            }
            return list;
        }


        public async Task<List<Priority>> GetAllPriority()
        {
            List<Priority> list = new List<Priority>();
            using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
            {
                connection.Open();
                var parameter = new DynamicParameters();
                var result = await connection.QueryAsync<Priority>("dbo.[sp_get_priority_all]", parameter, commandType: CommandType.StoredProcedure);
                if (result == null) return null;
                list = result.ToList();
            }
            return list;
        }
    }
}
