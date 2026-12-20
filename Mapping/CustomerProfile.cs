using AutoMapper;
using ServiceManagementAPI.DTOs.Customer;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Mapping
{
    public class CustomerProfile:Profile
    {
        public CustomerProfile()
        {
            //Request DTO -> Entity
            CreateMap<CustomerRequestDTO, Customer>();

            //Entity -> Response DTO
            CreateMap<Customer,CustomerResponseDTO>();
        }
    }
}
