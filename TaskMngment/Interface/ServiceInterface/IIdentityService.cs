using Microsoft.AspNetCore.Identity;

namespace TaskMngment.Interface.ServiceInterface
{
    public interface IIdentityService
    {
        Task<SignInResult> SignUsingPassword(string email, string password);
        Task AutoSignIn(IdentityUser user);
        Task<IdentityUser?> GetUserByEmail(string email);
        Task<IdentityUser?> GetUserByIdAsync(string id);
        Task<IdentityRole?> GetRoleByIdAsync(string id);
        Task<IList<string>> GetRoleAsync(IdentityUser user);
        Task<IdentityUser?> CreateUser(string email, string phoneNumber, string password, IEnumerable<string> roles);
        Task DeleteAsync(IdentityUser user);
        Task SetPasswordAsync(IdentityUser identuser, string password);
        Task ReSetPasswordAsync(string id, string password);
        Task<IdentityUser?> ExtendSession(string userId);
        Task UpdateUserIndentityStamps(IdentityUser user);
        Task Logout();
    }
}
