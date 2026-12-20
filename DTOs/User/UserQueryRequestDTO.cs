namespace ServiceManagementAPI.DTOs.User
{
    public class UserQueryRequestDTO
    {
        public string? search { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
        public string? sortBy { get; set; }
        public string? sortOrder { get; set; }
        public int pageNumber { get; set; } = 1;
        public int pageSize { get; set; } = 10;
    }
}
