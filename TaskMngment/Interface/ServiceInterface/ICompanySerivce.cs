using TaskMngment.Entity;
using TaskMngment.Model;

namespace TaskMngment.Interface.ServiceInterface
{
    public interface ICompanySerivce
    {
        Task<CompanyModel> Create(CompanyModel company);
        Task<Company?> GetCompanyById(int companyId);
        Task<Company?> GetCompanyByName(string name);
    }
}
