using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Interfaces
{
    public interface IServiceRequestRepository
    {
          Task<int> GetNextServiceRequestNumberAsync();

          Task<ServiceRequest> AddAsync(ServiceRequest serviceRequest);
        Task<ServiceRequest?> GetByIdAsync(int id);

        Task<(List<ServiceRequest> ServiceRequests, int TotalCount)> GetAllAsync(ServiceRequestQueryRequestDTO request);
        Task<ServiceRequest> UpdateAsync(ServiceRequest serviceRequest);
    }
}

