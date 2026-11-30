using warehouse_api.DTOs.Auth;

using warehouse_api.Services;

namespace warehouse_api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthTokenResult> LoginAsync(LoginRequestDto request);

        Task<AuthTokenResult> RefreshAsync(string rawRefreshToken);

        Task RevokeAsync(string? rawRefreshToken);
    }
}
