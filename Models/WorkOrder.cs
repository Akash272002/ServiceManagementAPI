using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string WorkOrderNumber { get; set; }

        [Required]
        public int ServiceRequestId { get; set; }

        [Required]
        [StringLength(1000)]
        public string WorkDescription { get; set; }

        [Required]
        [StringLength(20)]
        public string Priority { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public int? AssignedToUserId { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public ServiceRequest ServiceRequest { get; set; }

        public User AssignedToUser { get; set; }

        public User CreatedByUser { get; set; }
    }
}
