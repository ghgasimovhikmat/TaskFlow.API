using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.AuthDtos;

namespace TaskFlow.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext db, ITokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<TokenResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if(user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;
            return await IssueNewSessionAsync(user);
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var stored = await _db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenValue == refreshToken);
            if (stored is null) return false;
            stored.IsValid = false;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<TokenResponse?> RefreshTokenRequest(string RefreshToken)
        {
          var stored =await _db.RefreshTokens.Include(rt=>rt.User).FirstOrDefaultAsync(rt => rt.TokenValue == RefreshToken);
            if(stored is null) return null;


            // Reuse detection: this exact token was already rotated or revoked once before.
            // Someone presenting it again is a strong signal of theft - kill the whole family.
            if (!stored.IsValid)
            {
                await RevokeFamilyAsync(stored.UserId, stored.JwtId);
                return null;
            }

            if (stored.ExpiresAt < DateTime.UtcNow)
                return null;

            stored.IsValid = false; // single-use - this is the "rotation" part
            return await IssueNewSessionAsync(stored.User, stored.JwtId);
        }

        public async Task<TokenResponse?> RegisterAsync(RegisterRequest request)
        {
            if (await _db.Users.AnyAsync(u => u.Email == request.Email))
                return null;
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),

            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return await IssueNewSessionAsync(user);
        }

        private async Task<TokenResponse> IssueNewSessionAsync(User user, string? existingJwtId = null)
        {
            // A brand new login starts a new family; a rotation keeps the same family id
            // so the whole chain can be revoked together later if needed.
            var jwtId = existingJwtId ?? Guid.NewGuid().ToString();

            var (accessToken, accessExpiresAt) = _tokenService.CreateAccessToken(user, jwtId);
            var (refreshValue, refreshExpiresAt) = _tokenService.CreateRefreshToken();

            _db.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                JwtId = jwtId,
                TokenValue = refreshValue,
                IsValid = true,
                ExpiresAt = refreshExpiresAt
            });

            // Also flushes any pending change on an existing tracked entity
            // ( the old refresh token being marked invalid during rotation).
            await _db.SaveChangesAsync();

            return new TokenResponse(user.Id, user.Name, user.Email, user.Role, accessToken, refreshValue, accessExpiresAt);
        }

        private async Task RevokeFamilyAsync(int userId, string jwtId)
        {
            var family = await _db.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.JwtId == jwtId && rt.IsValid)
                .ToListAsync();

            if (family.Count == 0) return;

            foreach (var token in family)
                token.IsValid = false;

            await _db.SaveChangesAsync();
        }

    }

}
