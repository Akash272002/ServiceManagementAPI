using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderAssignRequestDTO
    {
        [Required]
        public int AssignedToUserId { get; set; }
    }
}
