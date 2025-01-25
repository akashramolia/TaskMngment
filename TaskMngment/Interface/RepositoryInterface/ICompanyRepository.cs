using TaskMngment.Entity;

namespace TaskMngment.Interface.RepositoryInterface
{
    public interface ICompanyRepository : IGenericRepository<Company>
    {
        Task<Company> Save(Company model);
        Task<Company?> GetById(int id);
        Task<Company?> GetByName(string name);
        Task Delete(int Id);
    }
}
