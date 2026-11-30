using Microsoft.EntityFrameworkCore;
using warehouse_api.Data;
using warehouse_api.Domain;
using warehouse_api.Repositories.Interfaces;

namespace warehouse_api.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly WarehouseDbContext _context;

        public RefreshTokenRepository(WarehouseDbContext context) { _context = context; }


        public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
        {
            return await _context.RefreshTokens
                .SingleOrDefaultAsync(token => token.TokenHash == tokenHash);
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens
                .AddAsync(refreshToken);
        }


        public async Task RevokeFamilyAsync(Guid familyId, DateTime revokedAtUtc)
        {
            // Revoke every still-active refresh token in this token family.
            // this is used when a refresh token is reused or the session is revoked.

            var activeTokens = await _context.RefreshTokens
                .Where(token => token.FamilyId == familyId && token.RevokedAtUtc == null)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAtUtc = revokedAtUtc;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }





    }
}
