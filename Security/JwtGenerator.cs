using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ClearerAssesment.Security
{
    public class JwtGenerator
    {
        private readonly string _secret;
        private readonly int _expiryMinutes;
        public JwtGenerator(IConfiguration config)
        {
            _secret = config["Jwt:Secret"] ?? throw new Exception("Jwt:Secret missing in config");
            _expiryMinutes = int.Parse(config["Jwt:ExpiryMinutes"] ?? "60");
        }
        public(string token, DateTime expiresAt) GenerateToken(string userId, string username)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(_expiryMinutes);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, userId),
                    new Claim("username", username)
                }),
                Expires = expires,
                SigningCredentials = creds
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var written = tokenHandler.WriteToken(token);
            return (written, expires);
        }

        public TokenValidationParameters GetValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret)),
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
            };
        }
    }
}
