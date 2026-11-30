using warehouse_api.Domain;

namespace warehouse_api.Services.Interfaces
{
    public interface ITokenService
    {

        (string Token, DateTime ExpiresAtUtc) CreateAccessToken(
        Employee employee);

        (string Token, DateTime ExpiresAtUtc) CreateRefreshToken();

        string HashRefreshToken(string rawRefreshToken);
    }
}
