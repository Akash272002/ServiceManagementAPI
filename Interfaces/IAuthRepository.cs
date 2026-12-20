using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsername(string username);

        Task AddRefreshToken(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshToken(string refreshToken);

        Task UpdateRefreshTokenAsync(RefreshToken refreshToken);
        Task<User?> GetUserByIdAsync(int userId);

        //forgot password code

        Task<User?> GetUserByEmailAsync(string email);

        Task AddPasswordResetOtpAsync(PasswordResetOtp otp);

        Task<PasswordResetOtp?> GetLatestPasswordResetOtpAsync(int userId);

        Task UpdatePasswordResetOtpAsync(PasswordResetOtp otp);

        Task RevokeUserRefreshTokensAsync(int userId);
            Task<PasswordResetOtp?> GetPasswordResetOtpByTokenHashAsync(string tokenHash);
        Task UpdateUserAsync(User user);
        Task CompletePasswordResetAsync(User user, PasswordResetOtp otp);
    }
}
