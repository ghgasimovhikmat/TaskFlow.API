using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.AuthDtos;

namespace TaskFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> Register(RegisterRequest request) {

            var result = await _authService.RegisterAsync(request);

            if(result is null) 
                return Conflict(ApiResponse<object>.Error(409, "Email already exists."));

            return StatusCode(201, ApiResponse<TokenResponse>.Created(result, "Account created successfully."));

        }
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result is null)
                return Unauthorized(ApiResponse<object>.Unauthorized("Invalid credentials."));

            return Ok(ApiResponse<TokenResponse>.Ok(result, "Login successful."));
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> Refresh(RefreshTokenRequest token)
        {
            var result = await _authService.RefreshTokenRequest(token.RefreshToken);

            if (result is null)
                return Unauthorized(ApiResponse<object>.Unauthorized(
                "Invalid or expired refresh token. If reuse was detected, all sessions for this account were revoked."));

            return Ok(ApiResponse<TokenResponse>.Ok(result, "Token refreshed successfully."));

        }

        [HttpPost("logout")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]

        public async Task<ActionResult<ApiResponse<TokenResponse>>> Logout(LogoutRequest request)
        {
            await _authService.LogoutAsync(request.RefreshToken);
            return Ok(ApiResponse<object>.NoContent("Logged out successfully."));
        }

    }
}
