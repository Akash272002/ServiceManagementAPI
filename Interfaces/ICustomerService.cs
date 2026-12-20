using ServiceManagementAPI.DTOs.Customer;

namespace ServiceManagementAPI.Interfaces
{
    public interface ICustomerService
    {
        public Task<CustomerResponseDTO> AddCustomerAsync(CustomerRequestDTO requet);
        public Task<CustomerResponseDTO> GetCustomerByIdAsync(int id);

        public Task<CustomerListResponseDTO> GetCustomerAsync(CustomerQueryRequestDTO request);
        Task<CustomerResponseDTO> UpdateCustomerAsync(int id,CustomerRequestDTO request);

        Task<CustomerResponseDTO> DeactivateCustomerAsync(int id);
        Task<CustomerResponseDTO> ReactivateCustomerAsync(int id);
    }
}
