using AutoMapper;
using ServiceManagementAPI.DTOs.CustomerCommunication;
using ServiceManagementAPI.Interfaces;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Services
{
    public class CustomerCommunicationService : ICustomerCommunicationService
    {
        private readonly ICustomerCommunicationRepository _repository;
        private readonly IMapper _mapper;

        public CustomerCommunicationService(ICustomerCommunicationRepository repository, IMapper mapper)
        {
            _repository =repository;
            _mapper = mapper;
        }

        public async Task<CustomerCommunicationResponseDTO> AddCommunicationAsync(int serviceRequestId, CustomerCommunicationRequestDTO request, int createdBy)
        {
            var communication = _mapper.Map<CustomerCommunication>(request);
            communication.ServiceRequestId = serviceRequestId;
            communication.CreatedBy = createdBy;
            communication.CreatedAt = DateTime.Now;

             var savedCommunication= await _repository.AddAsync(communication);
            return _mapper.Map<CustomerCommunicationResponseDTO>(savedCommunication);
        }

        public async Task<List<CustomerCommunicationResponseDTO>> GetCommunicationsAsync(int serviceRequestId)
        {
            var communications = await _repository.GetByServiceRequestIdAsync(serviceRequestId);

            return _mapper.Map<List<CustomerCommunicationResponseDTO>>(communications);
        }

    }
}
