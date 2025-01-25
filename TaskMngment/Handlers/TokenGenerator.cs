//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using TaskMngment.Entity;

//namespace TaskMngment.Handlers
//{
//    public class TokenGenerator
//    {
//        private string GenerateToken(AspNetUser user)
//        {
//            var issuer = configuration["Jwt:Issuer"];
//            var audience = configuration["Jwt:Audience"];
//            var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]);
//            var signingCredentials = new SigningCredentials(
//                                    new SymmetricSecurityKey(key),
//                                    SecurityAlgorithms.HmacSha512Signature
//                                );
//            var subject = new ClaimsIdentity(new[]
//{
//                    new Claim("UId", user.Id),
//                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
//                    new Claim("CompanyId", user.CompanyId.Value.ToString()),
//                    });
//            var expires = DateTime.UtcNow.AddMinutes(10);
//            var tokenDescriptor = new SecurityTokenDescriptor
//            {
//                Subject = subject,
//                Expires = DateTime.UtcNow.AddMinutes(10),
//                Issuer = issuer,
//                Audience = audience,
//                SigningCredentials = signingCredentials
//            };
//            var tokenHandler = new JwtSecurityTokenHandler();
//            var token = tokenHandler.CreateToken(tokenDescriptor);
//            var jwtToken = tokenHandler.WriteToken(token);
//            return jwtToken;
//        }
//    }
//}
