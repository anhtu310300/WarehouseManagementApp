using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using warehouse_api.Domain;
using warehouse_api.Services.Interfaces;

namespace warehouse_api.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime ExpiresAtUtc) CreateAccessToken(
        Employee employee)
        {
            var now = DateTime.UtcNow;

            var expiresAtUtc = now.AddMinutes(
                _configuration.GetValue<int>("Jwt:AccessTokenMinutes", 15));

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, employee.EmpId.ToString()),
            new(ClaimTypes.Name, employee.UserName)
        };

            if (!string.IsNullOrWhiteSpace(employee.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, employee.Role));
            }

            var encodedSigningKey =
                _configuration["Jwt:SigningKey"]
                ?? throw new InvalidOperationException(
                    "Jwt:SigningKey is not configured.");

            var signingKey = new SymmetricSecurityKey(
                Convert.FromBase64String(encodedSigningKey));

            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return (token, expiresAtUtc);
        }

        public (string Token, DateTime ExpiresAtUtc) CreateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            var rawToken = Convert.ToBase64String(randomBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

            var expiresAtUtc = DateTime.UtcNow.AddDays(
                _configuration.GetValue<int>("Jwt:RefreshTokenDays", 7));

            return (rawToken, expiresAtUtc);
        }

        public string HashRefreshToken(string rawRefreshToken)
        {
            var hashBytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(rawRefreshToken));

            return Convert.ToHexString(hashBytes);
        }
    }
}
