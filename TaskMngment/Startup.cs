using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using TaskMngment.Helper;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Repository;
using TaskMngment.Service;

namespace TaskMngment
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {

            services.AddMvc();
        }

        private static void ConfigurDependencies(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddIdentity<IdentityUser, IdentityRole>()
            //.AddRoles(IdentityRole)
            .AddEntityFrameworkStores<ApplicationDbContext>();
            //.AddUserStore<UserStore>()
            //.AddRoleStore<RoleStore<IdentityRole>>()
            //services.AddIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
            services.AddTransient(db => new SqlConnection(configuration.GetConnectionString("DefaultConnection")));
            //services.AddDistributedMemoryCache();

            //services.AddSession(option =>
            //{
            //    option.IdleTimeout = TimeSpan.FromMinutes(2);
            //    option.Cookie.HttpOnly = true;
            //    option.Cookie.IsEssential = true;
            //});
            //services.AddOptions();
            //services.Configure<TokenConfiguration>(configuration.GetSection(TokenConfiguration.SECTION_NAME));
            //services.Configure<PasswordConfiguration>(configuration.GetSection(PasswordConfiguration.SECTION_NAME));
            //services.Configure<CachingConfiguration>(configuration.GetSection(CachingConfiguration.SECTION_NAME));
            ////services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

            services.AddTransient<IIdentityService, IdentityUserService>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ICompanySerivce, CompanyService>();
            services.AddTransient<ICompanyRepository, CompanyRepository>();

        }
    }
}
