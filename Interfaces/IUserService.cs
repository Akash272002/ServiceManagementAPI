using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.User;

namespace ServiceManagementAPI.Interfaces
{
    public interface IUserService
    {
        public Task<UserListResponseDTO> GetUsersAsync(UserQueryRequestDTO request);
        Task<UserResponseDTO> AddUserAsync(UserRequestDTO request);

        Task<UserResponseDTO> UpdateUserAsync(int id, UserUpdateRequestDTO request);
        Task<UserResponseDTO> DeactivateUserAsync(int id);
        Task<UserResponseDTO> ReactivateUserAsync(int id);
        Task<UserResponseDTO> GetUserByIdAsync(int id);


    }
}
