using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface ICustomerCommunicationRepository
    {
        Task<CustomerCommunication> AddAsync(CustomerCommunication communication);

        Task<List<CustomerCommunication>> GetByServiceRequestIdAsync(int serviceRequestId);
    }
}
