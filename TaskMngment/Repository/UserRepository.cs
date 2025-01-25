using Dapper;
using System.Data.SqlClient;
using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;

namespace TaskMngment.Repository
{
    public class UserRepository : GenericRepository<AspNetUser>, IUserRepository
    {
        public UserRepository(SqlConnection connection) : base(connection)
        {
        }

        public async Task<AspNetUser?> UpdateUserInfo(AspNetUser model, string userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, System.Data.DbType.String);
            parameters.Add("@FirstName", model.FirstName, System.Data.DbType.String);
            parameters.Add("@LastName", model.LastName, System.Data.DbType.String);
            parameters.Add("@CompanyId", model.CompanyId, System.Data.DbType.String);
            parameters.Add("@Id", model.Id, System.Data.DbType.String);
            return (await this.UpsertWithParaAsync("sp_save_user", parameters)).FirstOrDefault();
        }


        public async Task<AspNetUser?> GetByPhoneNumber(string MobileNmber)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@PhoneNumber", MobileNmber, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_user_byPhoneNmber", parameters)).FirstOrDefault();
        }

        public async Task<IEnumerable<AspNetUser?>> GetByCompanyId(int companyId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", companyId, System.Data.DbType.Int32);
            return (await this.GetAsync("sp_get_user_byCompanyId", parameters));
        }

    }
}
