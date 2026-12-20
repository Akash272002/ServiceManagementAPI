using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.PasswordReset
{
    public class ForgotPasswordRequestDTO
    {
       
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
        
    }
}
