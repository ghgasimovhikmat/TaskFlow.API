namespace TaskFlow.Api.DTOs
{
    public class AuthDtos
    {
        public record RegisterRequest(string Name, string Email, string Password);

        public record LoginRequest(string Email, string Password);

        public record RefreshTokenRequest(string RefreshToken);

        public record LogoutRequest(string RefreshToken);

        public record TokenResponse(
            int UserId,
            string Name,
            string Email,
            string Role,
            string AccessToken,
            string RefreshToken,
            DateTime AccessTokenExpiresAt);
    }
}
