using Azure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskMngment.Entity;

namespace TaskMngment.Handlers
{
    public class TokenRseponseMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        public TokenRseponseMiddleware(RequestDelegate _next, IConfiguration configuration)
        {
            this._next = _next;
            _configuration = configuration;

        }
        public async Task Invoke(HttpContext context)
        {
            //try
            //{
            await _next(context);

            if (context.Response.StatusCode == 200)
            {
                var token = GenerateToken(context);
                if(string.IsNullOrEmpty(token))
                    context.Response.Headers.Add("token", token);
            }
            //}
            //catch (Exception ex)
            //{
            //    response.Redirect("/Home/Error", true);
            //}
        }

        private string GenerateToken(HttpContext context)
        {
            //IEnumerable<Claim> tokenData = new List<> ;
            //string token = string.Empty;
            //if (context.Request.Headers.ContainsKey("token"))
            //    token = context.Request.Headers["token"].ToString();
            string jwtToken = string.Empty;
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                var user = context.User;
                //var user = (ClaimsIdentity)User.Identity;
                var claims = user.Claims;
                if (claims != null)
                {

                    var issuer = _configuration["Jwt:Issuer"];
                    var audience = _configuration["Jwt:Audience"];
                    var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
                    var signingCredentials = new SigningCredentials(
                                            new SymmetricSecurityKey(key),
                                            SecurityAlgorithms.HmacSha512Signature
                                        );
                    var subject = new ClaimsIdentity(claims);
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
                    jwtToken = tokenHandler.WriteToken(token);
                }
            }
            return jwtToken;
        }
    }
}
