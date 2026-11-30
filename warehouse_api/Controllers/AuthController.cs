using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using warehouse_api.Common.Responses;
using warehouse_api.DTOs.Auth;
using warehouse_api.Services.Interfaces;

namespace warehouse_api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private const string RefreshCookieName = "warehouse_refresh";

        private readonly IAuthService _authService;
        private readonly IValidator<LoginRequestDto> _loginValidator;

        public AuthController(
            IAuthService authService,
            IValidator<LoginRequestDto> loginValidator)
        {
            _authService = authService;
            _loginValidator = loginValidator;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto request)
        {
            var validation =
                await _loginValidator.ValidateAsync(request);

            if (!validation.IsValid)
            {
                var messages = validation.Errors
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToList();

                return BadRequest(new ApiResponse<object?>
                {
                    Data = null,
                    ErrorMessages = messages,
                    IsSuccess = false
                });
            }

            try
            {
                var result = await _authService.LoginAsync(request);

                SetRefreshCookie(
                    result.RefreshToken,
                    result.RefreshTokenExpiresAtUtc);

                return Ok(new ApiResponse<LoginResponseDto>
                {
                    Data = result.Response,
                    Message = "Login successful",
                    IsSuccess = true
                });
            }
            catch (UnauthorizedAccessException exception)
            {
                return UnauthorizedFailure(exception.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var rawRefreshToken =
                Request.Cookies[RefreshCookieName];

            if (string.IsNullOrWhiteSpace(rawRefreshToken))
            {
                return UnauthorizedFailure(
                    "Refresh token is missing.");
            }

            try
            {
                var result =
                    await _authService.RefreshAsync(rawRefreshToken);

                SetRefreshCookie(
                    result.RefreshToken,
                    result.RefreshTokenExpiresAtUtc);

                return Ok(new ApiResponse<LoginResponseDto>
                {
                    Data = result.Response,
                    Message = "Token refreshed successfully",
                    IsSuccess = true
                });
            }
            catch (UnauthorizedAccessException exception)
            {
                ClearRefreshCookie();

                return UnauthorizedFailure(exception.Message);
            }
        }

        [AllowAnonymous]
        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke()
        {
            await _authService.RevokeAsync(
                Request.Cookies[RefreshCookieName]);

            ClearRefreshCookie();

            return Ok(new ApiResponse<object?>
            {
                Data = null,
                Message = "Logged out successfully",
                IsSuccess = true
            });
        }

        private void SetRefreshCookie(
            string refreshToken,
            DateTime expiresAtUtc)
        {
            Response.Cookies.Append(
                RefreshCookieName,
                refreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/api/auth",
                    Expires = expiresAtUtc
                });
        }

        private void ClearRefreshCookie()
        {
            Response.Cookies.Delete(
                RefreshCookieName,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/api/auth"
                });
        }

        private UnauthorizedObjectResult UnauthorizedFailure(
            string message)
        {
            return Unauthorized(new ApiResponse<object?>
            {
                Data = null,
                ErrorMessages = new List<string> { message },
                IsSuccess = false
            });
        }
    }
}