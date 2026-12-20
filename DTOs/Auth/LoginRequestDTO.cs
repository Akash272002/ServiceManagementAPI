using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.Auth
{
    public class LoginRequestDTO
    {
        [Required]
        public string username { get; set; } = string.Empty;
        [Required]
        public string password { get; set; } = string.Empty;
    }
}
