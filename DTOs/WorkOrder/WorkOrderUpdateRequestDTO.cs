using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.DTOs.WorkOrder
{
    public class WorkOrderUpdateRequestDTO
    {
        [Required]
        [StringLength(1000)]
        public string WorkDescription { get; set; }

        [Required]
        public string Priority { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
    }
}
