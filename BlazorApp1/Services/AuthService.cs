using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlazorApp1.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        // Użytkownicy demo — w produkcji zastąp bazą danych + bcrypt
        private static readonly Dictionary<string, (string Password, string Role)> Users = new()
        {
            { "admin", ("admin123", "Admin") },
            { "user",  ("user123",  "User")  }
        };

        public AuthService(IConfiguration config)
        {
            _config = config;
        }

        public Task<string?> LoginAsync(string username, string password)
        {
            if (!Users.TryGetValue(username, out var entry) || entry.Password != password)
                return Task.FromResult<string?>(null);

            return Task.FromResult<string?>(GenerateJwtToken(username, entry.Role));
        }

        private string GenerateJwtToken(string username, string role)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
