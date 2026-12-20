using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.DTOs.User;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IUserRepository
    {
        Task<(List<User> users, int totalCount)> GetAllUserAsync(UserQueryRequestDTO request); // this method return multiple value using tuple=(List<Customer> customers, int totalCount)
        Task<User> AddAsync(User user);

        Task<List<Role>> GetRoleAsync();

        Task<User?> GetByIdAsync(int id);

        Task<User?> UpdateAsync(User user);
    }
}
