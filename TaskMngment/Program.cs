using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data.SqlClient;
using System.Text;
using TaskMngment;
using TaskMngment.Handlers;
using TaskMngment.Helper;
using TaskMngment.Interface.RepositoryInterface;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Repository;
using TaskMngment.Service;

var builder = WebApplication.CreateBuilder(args);
//builder.WebHost.UseStartup<Startup>();
builder.Services.AddControllers();
builder.Services.AddCors(opt => opt.AddPolicy("AllowAllOrigins", policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("token")));
builder.Services.AddEndpointsApiExplorer();
ConfigurDependencies(builder.Services, builder.Configuration);
//builder.Services.AddCustomCors("AllowAllOrigins");

builder.Services.AddRouting(options => options.LowercaseUrls = true);
//builder.Services.AddVersioning();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = false,
        ValidateIssuerSigningKey = true
    };
});
//// Add configuration from appsettings.json
//builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//    .AddEnvironmentVariables();
var app = builder.Build();
app.UseCors("AllowAllOrigins");
app.UseMiddleware<TokenRseponseMiddleware>();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
IConfiguration configuration = app.Configuration;
IWebHostEnvironment environment = app.Environment;
app.MapControllers();

app.Run();



void ConfigurDependencies(IServiceCollection services, IConfiguration configuration)
{
    services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    //services.AddAutoMapper(typeof(ApplicationDbContext));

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
    services.AddTransient<ITaskService, TaskService>();
    services.AddTransient<ITaskRepository, TaskRepository>();
    services.AddTransient<ICommonService, CommonService>();

}