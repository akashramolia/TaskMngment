using Mapster;
using TaskMngment.Entity;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Model;

namespace TaskMngment.Service
{
    public class CompanyService : ICompanySerivce
    {
        private readonly ICompanyRepository companyRepository;
        private readonly IIdentityService identityService;
        private readonly IUserService userService;
        public CompanyService(ICompanyRepository companyRepository, IIdentityService identityService, IUserService userService)
        {
            this.companyRepository = companyRepository;
            this.identityService = identityService;
            this.userService = userService;

        }
        public async Task<CompanyModel> Create(CompanyModel model)
        {
            if (await companyRepository.GetByName(model.Name) != null)
                throw new Exception("Company Already Exist");
            if (await identityService.GetUserByEmail(model.AspNetUser.Email)  != null)
                throw new Exception("Email Already exist");
            if (await userService.GetUserByPhoneNumber(model.AspNetUser.PhoneNumber) != null)
                throw new Exception("Phone Number Already exist");
            var company = await companyRepository.Save(model.Adapt<Company>());
            if (company == null)
                throw new Exception("Company not created");
            var user = await identityService.CreateUser(model.AspNetUser.Email, model.AspNetUser.PhoneNumber, model.AspNetUser.Password, new List<string>() { RoleName.Admin });
            if (user == null)
            {
                await companyRepository.Delete(company.CompanyId);
                throw new Exception("User not created");
            }
            model.AspNetUser.CompanyId = company.CompanyId;
            model.AspNetUser.Id = user.Id;
            var aspuser = await userService.UpdateCompanyInfo(model.AspNetUser.Adapt<AspNetUser>() , user.Id);
            if (aspuser == null)
                throw new Exception("user not found");
            model.AspNetUser = aspuser.Adapt<AddUserModel>();
            model.CompanyId = company.CompanyId;
            return model;
        }

        public async Task<Company?> GetCompanyById(int companyId)
        {
            return await companyRepository.GetById(companyId);
        }

        public async Task<Company?> GetCompanyByName(string name)
        {
            return await companyRepository.GetByName(name);
        }

    }
}
