using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services.IService
{
    // The contract. AuthService depends on THIS, not on TokenService directly.
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateAccessToken(User user, string jwtId);
        (string Value, DateTime ExpiresAt) CreateRefreshToken();
    }
}
