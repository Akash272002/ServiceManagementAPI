using AutoMapper;
using ServiceManagementAPI.DTOs.WorkOrder;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Mapping
{
    public class WorkOrderprofile:Profile
    {
        public WorkOrderprofile()
        {
            CreateMap<WorkOrderRequestDTO, WorkOrder>();
            CreateMap<WorkOrder, WorkOrderResponseDTO>()
                .ForMember(
                dest=>dest.AssignedToUserName,
                opt=>opt.MapFrom(src=>src.AssignedToUser.DisplayName));
            CreateMap<WorkOrderUpdateRequestDTO, WorkOrder>();
            CreateMap<WorkOrderStatusHistory, WorkOrderStatusHistoryResponseDTO>()
                .ForMember(
                dest => dest.ChangeByName,
                opt => opt.MapFrom(src => src.ChangedByUser.Username));
              
        }
    }
}
