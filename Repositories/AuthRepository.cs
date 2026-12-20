using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Data;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _DbContext;
        public AuthRepository(AppDbContext context)
        {
            _DbContext = context;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            return await _DbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddRefreshToken(RefreshToken refreshToken)
        {
            await _DbContext.RefreshTokens.AddAsync(refreshToken);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetRefreshToken(string refreshToken)
        {
            return await _DbContext.RefreshTokens
                .Include(rt => rt.User)
                .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);
        }

        public async Task UpdateRefreshTokenAsync(RefreshToken refreshToken)
        {
            _DbContext.RefreshTokens.Update(refreshToken);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _DbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _DbContext.Users
                .Include(r => r.Role)
                .FirstOrDefaultAsync(u => u.Email == email);//searches for the first user whose email matches. If none matches, it returns null
        }
        public async Task AddPasswordResetOtpAsync(PasswordResetOtp otp)
        {
            await _DbContext.PasswordResetOtps.AddAsync(otp);
            await _DbContext.SaveChangesAsync();
        }

        public async Task<PasswordResetOtp?> GetLatestPasswordResetOtpAsync(int userId)
        {
            return await _DbContext.PasswordResetOtps
                .Where(p => p.UserId == userId)
                .OrderByDescending(cr => cr.CreatedAt)
                .FirstOrDefaultAsync();
        }

      public async  Task UpdatePasswordResetOtpAsync(PasswordResetOtp otp)
        {
             _DbContext.PasswordResetOtps.Update(otp);
            await _DbContext.SaveChangesAsync();
        }


       public async Task RevokeUserRefreshTokensAsync(int userId)
        {
            var refreshTokens = await _DbContext.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
                .ToListAsync();

            foreach(var token in refreshTokens)
            {
                token.RevokedAt = DateTime.Now;
            }
            await _DbContext.SaveChangesAsync();
        }

        public async Task<PasswordResetOtp?> GetPasswordResetOtpByTokenHashAsync(
    string tokenHash)
        {
            return await _DbContext.PasswordResetOtps
                .FirstOrDefaultAsync(otp =>
                    otp.ResetTokenHash == tokenHash);
        }
        public async Task UpdateUserAsync(User user)
        {
            _DbContext.Users.Update(user);
            await _DbContext.SaveChangesAsync();
        }
        public async Task CompletePasswordResetAsync(
    User user,
    PasswordResetOtp otp)
        {
            await using var transaction =
                await _DbContext.Database.BeginTransactionAsync();

            try
            {
                _DbContext.Users.Update(user);
                _DbContext.PasswordResetOtps.Update(otp);

                var activeTokens = await _DbContext.RefreshTokens
                    .Where(rt => rt.UserId == user.Id && rt.RevokedAt == null)
                    .ToListAsync();

                foreach (var token in activeTokens)
                {
                    token.RevokedAt = DateTime.UtcNow;
                }

                await _DbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
