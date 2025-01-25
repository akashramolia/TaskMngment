using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Interface.ServiceInterface;

namespace TaskMngment.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }
        public async Task<AspNetUser?> UpdateCompanyInfo(AspNetUser user, string userId)
        {
            return await userRepository.UpdateUserInfo(user, userId);
        }

        public async Task<AspNetUser?> GetUserByPhoneNumber(string phoneNumber)
        {
            return await  userRepository.GetByPhoneNumber(phoneNumber);
        }
    }
}
