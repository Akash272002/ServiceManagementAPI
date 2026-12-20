using AutoMapper;
using ServiceManagementAPI.DTOs.ServiceRequest;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Mapping
{
    public class ServiceRequestProfile:Profile
    {
        public ServiceRequestProfile()
        {
            CreateMap<ServiceRequestRequestDTO, ServiceRequest>();
            CreateMap<ServiceRequest, ServiceRequestResponseDTO>();
            CreateMap<ServiceRequestUpdateRequestDTO, ServiceRequest>();
        }
    }
}
