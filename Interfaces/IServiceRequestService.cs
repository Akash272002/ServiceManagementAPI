using ServiceManagementAPI.DTOs.ServiceRequest;

namespace ServiceManagementAPI.Interfaces
{
    public interface IServiceRequestService
    {
        Task<ServiceRequestResponseDTO> AddServiceRequestAsync(ServiceRequestRequestDTO request, int createdBy);

        Task<ServiceRequestResponseDTO?> GetByIdAsync(int id);

        Task<ServiceRequestListResponseDTO> GetAllServiceRequestAsync(ServiceRequestQueryRequestDTO request);

        Task<ServiceRequestResponseDTO> UpdateServiceRequestAsync(int id,ServiceRequestUpdateRequestDTO request);

        Task<ServiceRequestResponseDTO> AcceptServiceRequestAsync(int id);
        Task<ServiceRequestResponseDTO> RejectServiceRequestAsync(int id,string reason);

    }
}
