using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.PasswordReset
{
    public class ResetPasswordRequestDTO
    {
        [Required]
        public string ResetToken { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NewPassword),
            ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
