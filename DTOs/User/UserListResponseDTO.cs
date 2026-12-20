namespace ServiceManagementAPI.DTOs.User
{
    public class UserListResponseDTO
    {
        public List<UserResponseDTO> Users { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
}
