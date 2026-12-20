using ServiceManagementAPI.DTOs.CustomerCommunication;

namespace ServiceManagementAPI.Interfaces
{
    public interface ICustomerCommunicationService
    {
        Task<CustomerCommunicationResponseDTO> AddCommunicationAsync(int serviceRequestId,CustomerCommunicationRequestDTO request,int createdBy);

        Task<List<CustomerCommunicationResponseDTO>>GetCommunicationsAsync(int serviceRequestId);
    }
}
