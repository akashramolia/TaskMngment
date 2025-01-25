using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskMngment.Controllers.Common;
using TaskMngment.Entity;
using TaskMngment.Interface.ServiceInterface;
using TaskMngment.Model;

namespace TaskMngment.Controllers
{
    [Route("api/[controller]")]
    public class SecurityController : BaseController
    {
        private readonly IIdentityService identityService;
        private readonly IUserService userService;
        private readonly IConfiguration configuration;
        public SecurityController(IIdentityService identityService, IUserService userService, IConfiguration configuration)
        {
            this.identityService = identityService;
            this.userService = userService;
            this.configuration = configuration;
        }


        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();
                var user = await userService.GetUserByPhoneNumber(model.PhoneNumber);
                if (user == null) return BadRequest("Invalid Id or Password");
                var res = await identityService.SignUsingPassword(user.Email, model.Password);
                if (res.Succeeded)
                {
                    //Request.Headers.Add("TokenData",)
                    Response.Headers.Add("token", GenerateToken(user));
                    return Ok(user.Adapt<AspNetUserModel>());
                }
                else
                {
                    return BadRequest("Invalid Id or Password");
                }

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        private string GenerateToken(AspNetUser user)
        {
            var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];
            var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]);
            var signingCredentials = new SigningCredentials(
                                    new SymmetricSecurityKey(key),
                                    SecurityAlgorithms.HmacSha512Signature
                                );
            var subject = new ClaimsIdentity(new[]
{
                    new Claim("UId", user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("CompanyId", user.CompanyId.Value.ToString()),
                    });
            var expires = DateTime.UtcNow.AddMinutes(10);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = subject,
                Expires = DateTime.UtcNow.AddMinutes(10),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = signingCredentials
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);
            return jwtToken;
        }
        //private string IssueToken(AspNetUser user)
        //{
        //    // Creates a new symmetric security key from the JWT key specified in the app configuration.
        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
        //    // Sets up the signing credentials using the above security key and specifying the HMAC SHA256 algorithm.
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        //    // Defines a set of claims to be included in the token.
        //    var claims = new List<Claim>
        //    {
        //        // Custom claim using the user's ID.
        //        new Claim("Myapp_User_Id", user.Id.ToString()),
        //        // Standard claim for user identifier, using username.
        //        new Claim(ClaimTypes.NameIdentifier, user.FullName),
        //        // Standard claim for user's email.
        //        new Claim(ClaimTypes.Email, user.Email),
        //        // Standard JWT claim for subject, using user ID.
        //        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())
        //    };

        //    // Adds a role claim for each role associated with the user.
        //    user.Roles.ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role)));

        //    // Creates a new JWT token with specified parameters including issuer, audience, claims, expiration time, and signing credentials.
        //    var token = new JwtSecurityToken(
        //        issuer: configuration["Jwt:Issuer"],
        //        audience: configuration["Jwt:Audience"],
        //        claims: claims,
        //        expires: DateTime.Now.AddHours(1), // Token expiration set to 1 hour from the current time.
        //        signingCredentials: credentials);

        //    // Serializes the JWT token to a string and returns it.
        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}
    }
}

