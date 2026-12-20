using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Models
{
    public class WorkNote
    {

        public int Id { get; set; }
        [Required]
        public int WorkOrderId { get; set; }
        [Required]
        [StringLength(2000)]
        public string Note { get; set; }
        
        [StringLength(255)]
        public string? FileName { get; set; }

        [StringLength(500)]
        public string? FilePath { get; set; }

        [Required]
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public WorkOrder WorkOrder { get; set; }

        public User CreatedByUser { get; set; }
    }
}
