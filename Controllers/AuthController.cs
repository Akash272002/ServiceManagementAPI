using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.DTOs.Auth;
using ServiceManagementAPI.DTOs.PasswordReset;
using ServiceManagementAPI.Interfaces;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var result = await _authService.LoginAsync(request);
            return Ok(result);
        }

        [HttpPost("Relogin")]
        public async Task<IActionResult> ReLogin(String RefreshToken)
        {
            var result = await _authService.RefreshTokenAsync(RefreshToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-test")]
        public IActionResult AdminText()
        {
            return Ok("Admin access granted.");
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutRequestDTO requestDTO)
        {
            await _authService.LogoutAsync(requestDTO);
            return Ok(new
            {
                message = "Logout successfully"
            });
        }

        [HttpGet("exception-testing")]
        public IActionResult ExcptionTesting()
        {
            throw new Exception("this is a test exception.");
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDTO request)
        {
            await _authService.ForgotPasswordAsync(request);

            return Ok(new
            {
                message = "If the email is registered, password reset instructions will be sent."
            });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(
    VerifyOtpRequestDTO request)
        {
            var resetToken = await _authService.VerifyOtpAsync(request);

            return Ok(new
            {
                message = "OTP verified successfully.",
                resetToken
            });
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
    ResetPasswordRequestDTO request)
        {
            await _authService.ResetPasswordAsync(request);

            return Ok(new
            {
                message = "Password reset successfully. Please log in with your new password."
            });
        }
    }
}
