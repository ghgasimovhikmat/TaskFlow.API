using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services.IService;

namespace TaskFlow.Api.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        // Builds a signed, short-lived JWT (default 15 min, from appsettings.json).
        // Bakes in identity + role claims so the API can authorize requests without
        // ever hitting the database again, plus a jwtId that ties this token to its
        // refresh-token family for later revocation.
        public (string Token, DateTime ExpiresAt) CreateAccessToken(User user, string jwtId)
        {
            var minutes = _config.GetValue<int?>("Jwt:AccessTokenMinutes") ?? 15;
            var expiresAt = DateTime.UtcNow.AddMinutes(minutes);

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, jwtId)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        // Generates a cryptographically random secret (not a JWT - just 64 random
        // bytes as base64) and how long it should stay valid (default 7 days).
        // This is what the client holds onto and trades in for a new access token.
        public (string Value, DateTime ExpiresAt) CreateRefreshToken()
        {
            var days = _config.GetValue<int?>("Jwt:RefreshTokenDays") ?? 7;

            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var value = Convert.ToBase64String(randomBytes);

            return (value, DateTime.UtcNow.AddDays(days));
        }
    }
}
