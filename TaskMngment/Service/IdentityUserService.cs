using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using TaskMngment.Interface.ServiceInterface;

namespace TaskMngment.Service
{
    public class IdentityUserService : IIdentityService
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly IUserPhoneNumberStore<IdentityUser> _phoneNumberStore ;
        private readonly RoleManager<IdentityRole> _roleManager;
        
        public IdentityUserService(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager
            , IUserStore<IdentityUser> userStore, RoleManager<IdentityRole> roleManager)
        {
            this._signInManager = signInManager;
            this._userManager = userManager;
            this._userStore = userStore;
            this._emailStore = GetEmailStore();
            this._phoneNumberStore = GetPhoneStore();
            _roleManager = roleManager;

        }

        public async Task<SignInResult> SignUsingPassword(string email, string password)
        {
            return await _signInManager.PasswordSignInAsync(email, password, true, lockoutOnFailure: false);
        }

        public async Task<IdentityUser?> ExtendSession(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            await _signInManager.RefreshSignInAsync(user);

            return user;
        }

        public async Task AutoSignIn(IdentityUser user)
        {
            await _signInManager.SignInAsync(user, true);
        }
        public async Task<IdentityUser?> GetUserByEmail(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task DeleteAsync(IdentityUser user)
        {
            await _userManager.DeleteAsync(user);
        }
        public async Task<IdentityUser?> GetUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<IdentityRole?> GetRoleByIdAsync(string id)
        {
            return await _roleManager.FindByIdAsync(id);
        }

        public async Task<IList<string>> GetRoleAsync(IdentityUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }
        public async Task<IdentityUser?> CreateUser(string email, string phoneNumber, string password, IEnumerable<string> roles)
        {
            try
            {
                var identuser = Activator.CreateInstance<IdentityUser>();
                await SetEmail(identuser, email);
                await SetPhone(identuser, phoneNumber);
                var res = await _userManager.CreateAsync(identuser, password);
                if (roles != null && roles.Count() > 0)
                {
                    IdentityResult roleresult = await _userManager.AddToRolesAsync(identuser, roles);
                }
                return identuser;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task SetPasswordAsync(IdentityUser identuser, string password)
        {
            await _userManager.AddPasswordAsync(identuser, password);
            await _userManager.UpdateAsync(identuser);
        }

        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task ReSetPasswordAsync(string id, string password)
        {
            var identuser = await _userManager.FindByIdAsync(id);
            await _userManager.RemovePasswordAsync(identuser);
            await _userManager.AddPasswordAsync(identuser, password);
            await _userManager.UpdateAsync(identuser);

            //await _userManager.ResetPasswordAsync(identuser, password);
        }

        public async Task UpdateUserIndentityStamps(IdentityUser user)
        {
            await _userManager.UpdateAsync(user);
        }

        private async Task SetEmail(IdentityUser identuser, string email)
        {
            await _userStore.SetUserNameAsync(identuser, email, CancellationToken.None);
            await _emailStore.SetEmailAsync(identuser, email, CancellationToken.None);
        }

        private async Task SetPhone(IdentityUser identuser, string phone)
        {            
            await _phoneNumberStore.SetPhoneNumberAsync(identuser, phone, CancellationToken.None);
        }


        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }

        private IUserPhoneNumberStore<IdentityUser> GetPhoneStore()
        {
            if (!_userManager.SupportsUserPhoneNumber)
            {
                throw new NotSupportedException("The default UI requires a user store with phone support.");
            }
            return (IUserPhoneNumberStore<IdentityUser>)_userStore;
        }
    }
}
