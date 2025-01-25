using Dapper;
using System.Data.SqlClient;
using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;

namespace TaskMngment.Repository
{
    public class CompanyRepository : GenericRepository<Company>, ICompanyRepository
    {
        public CompanyRepository(SqlConnection connection) : base(connection)
        {
        }

        public async Task<Company?> GetById(int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", id, System.Data.DbType.Int32);
            return (await this.GetAsync("sp_get_company_byId", parameters)).FirstOrDefault();
        }

        public async Task<Company?> GetByName(string name)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Name", name, System.Data.DbType.String);
            return (await this.GetAsync("sp_get_company_byName", parameters)).FirstOrDefault();
        }

        public async Task<Company> Save(Company model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Name", model.Name, System.Data.DbType.String);
            parameters.Add("@CompanyId", model.CompanyId, System.Data.DbType.Int32);
            return await this.UpsertWithParaAsync("sp_save_company", model, parameters);
        }


        public async Task Delete(int Id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CompanyId", Id, System.Data.DbType.Int32);
            await this.UpsertWithParaAsync("sp_delete_company",  parameters);
        }
    }
}
