using AutoMapper;
using ServiceManagementAPI.DTOs.WorkNote;
using ServiceManagementAPI.Models;
using System.Runtime.ExceptionServices;

namespace ServiceManagementAPI.Mapping
{
    public class WorkNoteProfile:Profile
    {
        public WorkNoteProfile() {
            CreateMap<WorkNoteRequestDTO, WorkNote>();
            CreateMap<WorkNote, WorkNoteResponseDTO>().
                ForMember(
                dest => dest.CreatedByName,
                opt => opt.MapFrom(src => src.CreatedByUser.Username));
        }
    }
}
