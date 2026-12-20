using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.User
{
    public class UserRequestDTO
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Phone]
        public string? MobileNo { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
