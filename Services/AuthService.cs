using Microsoft.AspNetCore.Identity;
using ServiceManagementAPI.DTOs.Auth;
using ServiceManagementAPI.DTOs.PasswordReset;
using ServiceManagementAPI.Helpers;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class AuthService:IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly JWTHelper _jwtHelper;
        private readonly IConfiguration _Configuration;
        private readonly RefreshTokenHelper _refreshTokenHelper;
        private readonly EmailService _emailService;
        private readonly OtpHelper _otpHelper;
        public AuthService(IAuthRepository authRepository, PasswordHasher<User> passwordHasher, JWTHelper jwtHelper, IConfiguration configuration, RefreshTokenHelper refreshTokenHelper
            ,EmailService emailService, OtpHelper otpHelper)
        {
            _authRepository = authRepository;
            _passwordHasher = passwordHasher;
            _jwtHelper = jwtHelper;
            _Configuration = configuration;
            _refreshTokenHelper = refreshTokenHelper;
            _emailService = emailService;
            _otpHelper = otpHelper;
        }
        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO requestDto)
        {
            // get user from name
            var user = await _authRepository.GetUserByUsername(requestDto.username);
            // send exception if user not found
            if(user == null)
            {
                throw new Exception("Invalid username");
            }
            //Verify password
            var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, requestDto.password);
            if (passwordResult== PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid Password");
            }
            // Verify user is Active or not
            if (!user.IsActive)
            {
                throw new Exception("User account is InActive");
            }
            //generate access token
            var accessToken = _jwtHelper.GenerateAccessToken(user);
            // generate refresh token
            var refreshTokenValue = _refreshTokenHelper.GenerateRefreshToken();
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(2),
            };
            await _authRepository.AddRefreshToken(refreshToken);
            //add expiration time
            var expirationMinutes = int.Parse(_Configuration["Jwt:AccessTokenExpirationMinutes"]!);
            var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);
            return new LoginResponseDTO
            {
                AccessToken = accessToken,
                ExpiresAt = expiresAt,
                RefreshToken = refreshTokenValue,
                user = new UserInfoDTO
                {
                    Id = user.Id,
                    username = user.Username,
                    DisplayName = user.DisplayName,
                    Role = user.Role.Name
                }

            };
        }

        public async Task<LoginResponseDTO> RefreshTokenAsync(string refreshToken)
        {
            var existingToken = await _authRepository.GetRefreshToken(refreshToken);

            if(existingToken == null)
            {
                throw new Exception("Invalid refresh tokern.");
            }

            if(existingToken.RevokedAt != null)
            {
                throw new Exception("Reresh tokern has been revoked.");
            }

            if(existingToken.ExpiresAt<= DateTime.UtcNow)
            {
                throw new Exception("Refresh tokern has expired.");
            }

            var user = existingToken.User;

            if (!user.IsActive)
            {
                throw new Exception("User account is inactive.");
            }
            // generate refresh token
            var newAccessToken = _jwtHelper.GenerateAccessToken(user);
            // set access token expiratin time
            var expirationMinutes = int.Parse(_Configuration["Jwt:AccessTokenExpirationMinutes"]!);
            var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

            // generate refresh token
            var newRefreshToken = _refreshTokenHelper.GenerateRefreshToken();
            var refreshTokenData = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(2),
            };
            await _authRepository.AddRefreshToken(refreshTokenData);

            //Save old token's RevokedAt
            existingToken.RevokedAt = DateTime.UtcNow;
            await _authRepository.UpdateRefreshTokenAsync(existingToken);

            return new LoginResponseDTO
            {
                AccessToken = newAccessToken,
                ExpiresAt = expiresAt,
                RefreshToken = newRefreshToken,
                user = new UserInfoDTO
                {
                    Id = user.Id,
                    username = user.Username,
                    DisplayName = user.DisplayName,
                    Role = user.Role.Name
                }
            };
        }

        public async Task LogoutAsync(LogoutRequestDTO requestDTO)
        {
         var refreshToken= await  _authRepository.GetRefreshToken(requestDTO.RefreshToken);
            if(refreshToken == null)
            {
                throw new Exception("Invalid refresh token");
            }
            if (refreshToken.RevokedAt != null)
                return;

            refreshToken.RevokedAt = DateTime.Now;
            await _authRepository.UpdateRefreshTokenAsync(refreshToken);
        }

        public async Task ForgotPasswordAsync(ForgotPasswordRequestDTO request)
        {
            var user = await _authRepository.GetUserByEmailAsync(
                request.Email.Trim());

            // Return the same response whether the email exists or not.
            if (user == null || !user.IsActive)
            {
                return;
            }

            var existingOtp =
                await _authRepository.GetLatestPasswordResetOtpAsync(user.Id);

            // Enforce a 60-second resend cooldown.
            if (existingOtp != null &&
                existingOtp.CreatedAt > DateTime.UtcNow.AddSeconds(-60))
            {
                throw new InvalidOperationException(
                    "Please wait 60 seconds before requesting another OTP.");
            }

            // Invalidate the previous OTP.
            if (existingOtp != null)
            {
                existingOtp.IsUsed = true;
                await _authRepository.UpdatePasswordResetOtpAsync(existingOtp);
            }

            // Generate and hash a new OTP.
            string otp = _otpHelper.GenerateOtp();
            string otpHash = _otpHelper.HashOtp(otp);

            var passwordResetOtp = new PasswordResetOtp
            {
                UserId = user.Id,
                OtpHash = otpHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                CreatedAt = DateTime.UtcNow,
                FailedAttempts = 0,
                IsUsed = false,
                IsVerified = false
            };

            await _authRepository.AddPasswordResetOtpAsync(passwordResetOtp);

            // Send the OTP to the user's email.
            await _emailService.SendEmailAsync(
                user.Email!,
                "Password Reset OTP",
                $"Your password reset OTP is {otp}. " +
                "It expires in 5 minutes. Do not share this code with anyone.");
        }

        public async Task<string> VerifyOtpAsync(VerifyOtpRequestDTO request)
        {
            var user = await _authRepository.GetUserByEmailAsync(
                request.Email.Trim());

            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException("Invalid or expired OTP.");
            }

            var otpRecord =
                await _authRepository.GetLatestPasswordResetOtpAsync(user.Id);

            if (otpRecord == null ||
                otpRecord.IsUsed ||
                otpRecord.ExpiresAt <= DateTime.UtcNow ||
                otpRecord.FailedAttempts >= 5)
            {
                throw new InvalidOperationException("Invalid or expired OTP.");
            }

            if (!_otpHelper.VerifyOtp(request.Otp, otpRecord.OtpHash))
            {
                otpRecord.FailedAttempts++;

                await _authRepository.UpdatePasswordResetOtpAsync(otpRecord);

                throw new InvalidOperationException("Invalid or expired OTP.");
            }

            // Generate a reset token after successful OTP verification.
            string resetToken = _otpHelper.GenerateResetToken();

            otpRecord.IsUsed = true;
            otpRecord.IsVerified = true;
            otpRecord.ResetTokenHash = _otpHelper.HashOtp(resetToken);
            otpRecord.ResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(10);

            await _authRepository.UpdatePasswordResetOtpAsync(otpRecord);

            return resetToken;
        }

        public async Task ResetPasswordAsync(ResetPasswordRequestDTO request)
        {
            // Find the OTP record containing the reset-token hash.
            var otpRecord = await _authRepository
                .GetPasswordResetOtpByTokenHashAsync(
                    _otpHelper.HashOtp(request.ResetToken));

            if (otpRecord == null ||
                !otpRecord.IsVerified ||
                otpRecord.ResetTokenExpiresAt == null ||
                otpRecord.ResetTokenExpiresAt <= DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "Invalid or expired reset token.");
            }

            var user = await _authRepository.GetUserByIdAsync(
                otpRecord.UserId);

            if (user == null || !user.IsActive)
            {
                throw new InvalidOperationException(
                    "Invalid or expired reset token.");
            }

            // Hash the new password using ASP.NET Core's password hasher.
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);

            // Invalidate the reset token.
            otpRecord.IsVerified = false;
            otpRecord.ResetTokenHash = null;
            otpRecord.ResetTokenExpiresAt = null;
            otpRecord.IsUsed = true;

            await _authRepository.CompletePasswordResetAsync(user, otpRecord);
        }
    }
}
