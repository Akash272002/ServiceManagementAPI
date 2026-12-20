using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderRequestDTO
    {
        [Required]
        public int ServiceRequestId { get; set; }

        [Required]
        [StringLength(1000)]
        public string WorkDescription { get; set; }

      
        public string? Priority { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

    }
}
