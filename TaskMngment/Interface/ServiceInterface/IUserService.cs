using TaskMngment.Entity;

namespace TaskMngment.Interface.ServiceInterface
{
    public interface IUserService
    {
        Task<AspNetUser?> UpdateCompanyInfo(AspNetUser user, string userId);
        Task<AspNetUser?> GetUserByPhoneNumber(string phoneNumber);
    }
}
