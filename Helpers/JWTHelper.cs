using Microsoft.IdentityModel.Tokens;
using ServiceManagementAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ServiceManagementAPI.Helpers
{
    public class JWTHelper
    {
        private readonly IConfiguration _Configuration;
        public JWTHelper(IConfiguration configuration)
        {
            _Configuration = configuration;
        }

        public string GenerateAccessToken(User user)
        {
            //access the configurations from appSetting.json
            var key = _Configuration["Jwt:Key"]!; // != give the gurantee the value is not nullable, other wise C# thinking the value migth be nullable.
            var issuer = _Configuration["Jwt:Issuer"];
            var audience = _Configuration["Jwt:Audience"];
            var expirationMinutes = int.Parse(_Configuration["Jwt:AccessTokenExpirationMinutes"]!);

            //Make a claim of user information
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim("DisplayName",user.DisplayName),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            // Encode security key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

            // make credentials by giving security key and security algorithm for decode key
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Create access token
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims:claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials:credentials);

            // convet access token into string and return
            return new JwtSecurityTokenHandler().WriteToken(token);
                
        }
    }
}
