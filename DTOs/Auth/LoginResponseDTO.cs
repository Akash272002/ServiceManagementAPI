namespace ServiceManagementAPI.DTOs.Auth
{
    public class LoginResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public UserInfoDTO user { get; set; } = null;

    }
    public class UserInfoDTO
    {
        public int Id { get; set; }
        public string username { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

    }
}
