namespace ServiceManagementAPI.DTOs.User
{
    public class UserUpdateRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? MobileNo { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}
