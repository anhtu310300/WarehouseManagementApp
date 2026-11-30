using warehouse_api.Domain;

namespace warehouse_api.Repositories.Interfaces
{
    public interface IRefreshTokenRepository
    {

        Task<RefreshToken?> GetByHashAsync(string tokenHash);

        Task AddAsync(RefreshToken refreshToken);

        Task RevokeFamilyAsync(Guid familyId, DateTime revokedAtUtc);

        Task SaveChangesAsync();
    }
}
