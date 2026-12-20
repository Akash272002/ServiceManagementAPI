using AutoMapper;
using ServiceManagementAPI.DTOs.CustomerCommunication;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Mapping
{
    public class CustomerCommunicationProfile:Profile
    {
        public CustomerCommunicationProfile()
        {
            CreateMap<CustomerCommunicationRequestDTO, CustomerCommunication>();
            CreateMap<CustomerCommunication, CustomerCommunicationResponseDTO>();
        }
    }
}
