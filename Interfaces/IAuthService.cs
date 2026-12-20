using ServiceManagementAPI.DTOs.Auth;
using ServiceManagementAPI.DTOs.PasswordReset;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> LoginAsync(LoginRequestDTO requestDto);
        Task<LoginResponseDTO> RefreshTokenAsync(string refreshToken);

        Task LogoutAsync(LogoutRequestDTO requestDTO);

        Task ForgotPasswordAsync(ForgotPasswordRequestDTO request);
        Task<string> VerifyOtpAsync(VerifyOtpRequestDTO request);
        Task ResetPasswordAsync(ResetPasswordRequestDTO request);
    }
}
