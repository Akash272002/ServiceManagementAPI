using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class ServiceRequestService:IServiceRequestService
    {
        private readonly IServiceRequestRepository _repository;
        private readonly IMapper _mapper;
        public ServiceRequestService(IServiceRequestRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ServiceRequestResponseDTO> AddServiceRequestAsync(ServiceRequestRequestDTO request , int createdBy)
        {
            var nextNumber =await _repository.GetNextServiceRequestNumberAsync();
            var serviceRequest = _mapper.Map<ServiceRequest>(request);
            serviceRequest.RequestNumber = $"REQ-{nextNumber:D4}";
            serviceRequest.Status = "New";
            serviceRequest.CreatedBy = createdBy;
            serviceRequest.CreatedAt = DateTime.Now;

            var savedServiceRequest = await _repository.AddAsync(serviceRequest);
            return _mapper.Map<ServiceRequestResponseDTO>(savedServiceRequest);
        }
        public async Task<ServiceRequestResponseDTO> GetByIdAsync(int id)
        {
            var servicreRequest = await _repository.GetByIdAsync(id);

            if(servicreRequest == null)
            {
                throw new Exception("Service not found.");
            }
            var result= _mapper.Map<ServiceRequestResponseDTO>(servicreRequest);
            return result;
        }
        public async Task<ServiceRequestListResponseDTO> GetAllServiceRequestAsync(ServiceRequestQueryRequestDTO request)
        {
            var (result,totalCount) = await _repository.GetAllAsync(request);
            var resultResponse = _mapper.Map<List<ServiceRequestResponseDTO>>(result);
            return new ServiceRequestListResponseDTO
            {
                serviceRequests = resultResponse,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }

       public async Task<ServiceRequestResponseDTO> UpdateServiceRequestAsync(int id, ServiceRequestUpdateRequestDTO request)
        {
            var requestData = await _repository.GetByIdAsync(id);
            if (requestData.Status != "New")
                throw new Exception("Only new service request can be updated.");
            _mapper.Map(request, requestData);
            var result = await _repository.UpdateAsync(requestData);
            var resultResponse = _mapper.Map<ServiceRequestResponseDTO>(result);
            return resultResponse;
        }

        public async Task<ServiceRequestResponseDTO> AcceptServiceRequestAsync(int id)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request.Status != "New")
                throw new Exception("Only new service request can be accepted.");
            request.Status = "Accepted";
            var result = await _repository.UpdateAsync(request);
            var resultResponse = _mapper.Map<ServiceRequestResponseDTO>(result);
            return resultResponse;
        }
        public async Task<ServiceRequestResponseDTO> RejectServiceRequestAsync(int id,string reason)
        {
            var request = await _repository.GetByIdAsync(id);
            if (request.Status != "New")
                throw new Exception("Only new service request can be rejected.");
            request.Status = "Rejected";
            request.RejectedReason = reason;
            var result = await _repository.UpdateAsync(request);
            var resultResponse = _mapper.Map<ServiceRequestResponseDTO>(result);
            return resultResponse;
        }

    }
}
