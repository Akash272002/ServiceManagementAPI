using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface ICustomerRepository
    {
        Task<(List<Customer> customers, int totalCount)> GetAllCustomerAsync(CustomerQueryRequestDTO request); // this method return multiple value using tuple=(List<Customer> customers, int totalCount)

        Task<Customer?> GetByIdAsync(int id);

        Task<Customer?> GetByMobileNOAsync(string mobileNo);
        Task<int> GetNextCustomerCodeNumberAsync();
        Task<Customer> AddAsync(Customer customer);
        Task<Customer?> UpdateAsync(Customer customer);
    }
}
