using static TaskFlow.Api.DTOs.AuthDtos;

namespace TaskFlow.Api.Services.IService
{
    public interface IAuthService
    {
        Task<TokenResponse?> RegisterAsync(RegisterRequest request);
        Task<TokenResponse?> LoginAsync(LoginRequest request);
        Task<TokenResponse?> RefreshTokenRequest(string RefreshToken);
        Task<bool> LogoutAsync(string refreshToken);
    }
}
