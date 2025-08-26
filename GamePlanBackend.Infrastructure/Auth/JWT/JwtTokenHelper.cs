using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace GamePlanBackend.Infrastructure.Auth.JWT
{
    public class JwtTokenHelper
    {
        public static string GenerateToken(
            string name,
            string email,
            int userId,
            JWTSettings settings 
        )
        {
            if (string.IsNullOrWhiteSpace(settings.SecretKey) || Encoding.UTF8.GetByteCount(settings.SecretKey) < 16)
                throw new ArgumentException("Secret key is invalid. Minimum 16 characters.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Email, email),
                new Claim("AppName", "GamePlanBackend"),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = settings.Issuer,
                Audience = settings.Audience,
                NotBefore = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddMinutes(settings.AuthTokenDurationInMinutes),
                SigningCredentials = creds
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

        public static IDictionary<string, string> DecodeToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(token) as JwtSecurityToken
                ?? throw new ArgumentException("Invalid token.");

            return jwtToken.Claims.ToDictionary(c => c.Type, c => c.Value);
        }
    }
}
