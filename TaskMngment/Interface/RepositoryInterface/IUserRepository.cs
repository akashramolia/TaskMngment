using TaskMngment.Entity;

namespace TaskMngment.Interface.RepositoryInterface
{
    public interface IUserRepository : IGenericRepository<AspNetUser>
    {
        Task<AspNetUser?> UpdateUserInfo(AspNetUser model, string userId);
        Task<AspNetUser?> GetByPhoneNumber(string MobileNmber);
        Task<IEnumerable<AspNetUser?>> GetByCompanyId(int companyId);
    }
}
